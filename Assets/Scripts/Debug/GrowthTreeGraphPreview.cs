using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 공격 성장 데이터를 노드 그래프로 보여 주는 임시 검증 화면이다.
/// 이 컴포넌트는 런타임 데이터만 변경하므로 ScriptableObject 원본은 수정하지 않는다.
/// </summary>
public class GrowthTreeGraphPreview : MonoBehaviour
{
    [SerializeField] private AttackDataSO attackData;
    [SerializeField] private string title = "포격 성장 트리";

    private AttackRuntimeData runtime;
    private Vector2 scroll;
    private AttackGrowthNode hoveredNode;
    private readonly Dictionary<string, Rect> nodeRects = new Dictionary<string, Rect>();
    private readonly Dictionary<string, int> depths = new Dictionary<string, int>();
    private readonly Dictionary<string, string> lanes = new Dictionary<string, string>();

    private const float NodeWidth = 178f;
    private const float NodeHeight = 92f;
    private const float ColumnGap = 96f;
    private const float RowGap = 26f;
    private const float TreeTop = 148f;
    private const float TreeLeft = 36f;

    private void Awake()
    {
        ResetPreview();
    }

    private void OnGUI()
    {
        if (attackData == null || attackData.growthTree == null)
        {
            GUI.Label(new Rect(24, 24, 700, 30), "AttackDataSO 또는 Growth Tree가 연결되지 않았습니다.");
            return;
        }

        DrawHeader();
        BuildLayout();

        Rect viewport = new Rect(20, 116, Screen.width - 40, Screen.height - 136);
        Rect content = GetContentRect(viewport);
        scroll = GUI.BeginScrollView(viewport, scroll, content);

        DrawStageHeaders();
        DrawConnections();
        DrawNodes();
        GUI.EndScrollView();

        if (hoveredNode != null)
            DrawTooltip(hoveredNode);
    }

    private void DrawHeader()
    {
        GUIStyle heading = new GUIStyle(GUI.skin.label) { fontSize = 25, fontStyle = FontStyle.Bold, normal = { textColor = Color.white } };
        GUIStyle subheading = new GUIStyle(GUI.skin.label) { fontSize = 14, normal = { textColor = new Color(0.66f, 0.73f, 0.84f) } };
        GUI.Label(new Rect(24, 20, 600, 35), title, heading);
        GUI.Label(new Rect(24, 56, 1100, 24), "획득한 노드와 지금 선택 가능한 다음 단계만 표시합니다. 숨겨진 노드는 아직 해금 조건을 만족하지 않은 노드입니다.", subheading);
        GUI.Label(new Rect(24, 82, 900, 22), $"레벨 {runtime.level}  ·  획득 {runtime.selectedGrowthNodeIds.Count} / {attackData.growthTree.nodes.Count}", subheading);

        if (GUI.Button(new Rect(Screen.width - 126, 32, 102, 38), "초기화")) ResetPreview();
    }

    private void BuildLayout()
    {
        nodeRects.Clear();
        depths.Clear();
        lanes.Clear();
        List<AttackGrowthNode> nodes = GetVisibleNodes().ToList();
        foreach (AttackGrowthNode node in nodes)
        {
            depths[node.id] = (int)ResolveStage(node);
            lanes[node.id] = ResolveLane(node);
        }

        foreach (IGrouping<int, AttackGrowthNode> column in nodes.GroupBy(node => depths[node.id]).OrderBy(group => group.Key))
        {
            int row = 0;
            foreach (AttackGrowthNode node in column.OrderBy(node => lanes[node.id]).ThenBy(node => node.displayName))
            {
                nodeRects[node.id] = new Rect(TreeLeft + column.Key * (NodeWidth + ColumnGap), TreeTop + row * (NodeHeight + RowGap), NodeWidth, NodeHeight);
                row++;
            }
        }
    }

    private IEnumerable<AttackGrowthNode> GetVisibleNodes()
    {
        return attackData.growthTree.nodes.Where(node =>
            node != null &&
            !string.IsNullOrEmpty(node.id) &&
            (runtime.selectedGrowthNodeIds.Contains(node.id) || CanSelect(node)));
    }

    private static AttackGrowthNodeStage ResolveStage(AttackGrowthNode node)
    {
        if (node.graphStage != AttackGrowthNodeStage.Auto) return node.graphStage;
        if (!string.IsNullOrEmpty(node.exclusiveGroup)) return AttackGrowthNodeStage.Final;
        if (node.grantedBehaviors != null && node.grantedBehaviors.Contains(AttackBehavior.ExplodeOnHit)) return AttackGrowthNodeStage.Advanced;
        if (node.requiredBehaviors != null && node.requiredBehaviors.Contains(AttackBehavior.ExplodeOnHit)) return AttackGrowthNodeStage.Advanced;
        if (node.grantedBehaviors != null && node.grantedBehaviors.Any()) return AttackGrowthNodeStage.Branch;
        if (node.requiredBehaviors != null && node.requiredBehaviors.Any()) return AttackGrowthNodeStage.BranchUpgrade;
        if (node.requirements != null && node.requirements.Any()) return AttackGrowthNodeStage.Preparation;
        return AttackGrowthNodeStage.Foundation;
    }

    private static string ResolveLane(AttackGrowthNode node)
    {
        if (!string.IsNullOrWhiteSpace(node.graphLane)) return node.graphLane;
        if (!string.IsNullOrEmpty(node.exclusiveGroup)) return "최종";

        IEnumerable<AttackBehavior> behaviors = (node.grantedBehaviors ?? new List<AttackBehavior>())
            .Concat(node.requiredBehaviors ?? new List<AttackBehavior>());
        if (behaviors.Any(behavior => behavior == AttackBehavior.MergeProjectiles || behavior == AttackBehavior.GiantMergedProjectile || behavior == AttackBehavior.MergedFragmentProjectile || behavior == AttackBehavior.SiegeMergedProjectile)) return "합체";
        if (behaviors.Any(behavior => behavior == AttackBehavior.FragmentOnHit || behavior == AttackBehavior.HomingFragment || behavior == AttackBehavior.FragmentExplosion || behavior == AttackBehavior.ChainExplosionProjectile)) return "파편";
        if (behaviors.Any(behavior => behavior == AttackBehavior.LargeProjectile)) return "대형";
        if (behaviors.Any(behavior => behavior == AttackBehavior.ExplodeOnHit || behavior == AttackBehavior.LingeringFire)) return "폭발";
        return "공통";
    }

    private int GetDepth(AttackGrowthNode node, HashSet<string> visiting)
    {
        if (depths.TryGetValue(node.id, out int knownDepth)) return knownDepth;
        if (!visiting.Add(node.id)) return 0;

        int depth = 0;
        foreach (string parentId in GetParentIds(node))
        {
            AttackGrowthNode parent = attackData.growthTree.nodes.FirstOrDefault(candidate => candidate != null && candidate.id == parentId);
            if (parent != null) depth = Mathf.Max(depth, GetDepth(parent, visiting) + 1);
        }
        visiting.Remove(node.id);
        depths[node.id] = depth;
        return depth;
    }

    private IEnumerable<string> GetParentIds(AttackGrowthNode node)
    {
        if (node.requirements != null)
            foreach (AttackGrowthRequirement requirement in node.requirements)
                if (requirement != null && !string.IsNullOrEmpty(requirement.nodeId)) yield return requirement.nodeId;

        if (node.requiredBehaviors != null)
            foreach (AttackBehavior behavior in node.requiredBehaviors)
            {
                AttackGrowthNode source = attackData.growthTree.nodes.FirstOrDefault(candidate =>
                    candidate != null && candidate.grantedBehaviors != null && candidate.grantedBehaviors.Contains(behavior));
                if (source != null) yield return source.id;
            }
    }

    private Rect GetContentRect(Rect viewport)
    {
        float width = Mathf.Max(viewport.width - 20f, nodeRects.Values.DefaultIfEmpty(new Rect()).Max(rect => rect.xMax) + TreeLeft);
        float height = Mathf.Max(viewport.height - 20f, nodeRects.Values.DefaultIfEmpty(new Rect()).Max(rect => rect.yMax) + TreeTop);
        return new Rect(0, 0, width, height);
    }

    private void DrawConnections()
    {
        foreach (AttackGrowthNode node in GetVisibleNodes())
        {
            if (!nodeRects.TryGetValue(node.id, out Rect childRect)) continue;
            foreach (string parentId in GetParentIds(node).Distinct())
            {
                if (!nodeRects.TryGetValue(parentId, out Rect parentRect)) continue;
                bool active = runtime.selectedGrowthNodeIds.Contains(node.id) && runtime.selectedGrowthNodeIds.Contains(parentId);
                DrawLine(parentRect.center + Vector2.right * (NodeWidth * .5f), childRect.center - Vector2.right * (NodeWidth * .5f), active ? new Color(1f, .55f, .18f) : new Color(.24f, .32f, .44f), active ? 4f : 2f);
            }
        }
    }

    private void DrawStageHeaders()
    {
        foreach (AttackGrowthNodeStage stage in Enum.GetValues(typeof(AttackGrowthNodeStage)))
        {
            if (stage == AttackGrowthNodeStage.Auto) continue;
            int stageIndex = (int)stage;
            if (!depths.Values.Contains(stageIndex)) continue;

            Rect rect = new Rect(TreeLeft + stageIndex * (NodeWidth + ColumnGap), 102f, NodeWidth, 30f);
            DrawRect(rect, new Color(.12f, .20f, .31f));
            DrawOutline(rect, new Color(.29f, .42f, .57f));
            GUIStyle style = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 12,
                fontStyle = FontStyle.Bold,
                normal = { textColor = new Color(.83f, .90f, .98f) }
            };
            GUI.Label(rect, GetStageLabel(stage), style);
        }
    }

    private static string GetStageLabel(AttackGrowthNodeStage stage)
    {
        switch (stage)
        {
            case AttackGrowthNodeStage.Foundation: return "1. 기초 성장";
            case AttackGrowthNodeStage.Preparation: return "2. 조건 준비";
            case AttackGrowthNodeStage.Branch: return "3. 분기 선택";
            case AttackGrowthNodeStage.BranchUpgrade: return "4. 분기 강화";
            case AttackGrowthNodeStage.Advanced: return "5. 고급 효과";
            case AttackGrowthNodeStage.Final: return "6. 최종 형태";
            default: return string.Empty;
        }
    }

    private void DrawNodes()
    {
        hoveredNode = null;
        foreach (AttackGrowthNode node in GetVisibleNodes().Where(node => nodeRects.ContainsKey(node.id)))
        {
            Rect rect = nodeRects[node.id];
            bool selected = runtime.selectedGrowthNodeIds.Contains(node.id);
            bool available = CanSelect(node);
            Color color = selected ? new Color(.78f, .27f, .12f) : available ? new Color(.18f, .38f, .43f) : new Color(.11f, .16f, .24f);
            DrawRect(rect, color);
            DrawOutline(rect, selected ? new Color(1f, .73f, .34f) : available ? new Color(.38f, .82f, .80f) : new Color(.27f, .36f, .48f));

            GUIStyle nodeTitle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 15, fontStyle = FontStyle.Bold, wordWrap = true, normal = { textColor = selected || available ? Color.white : new Color(.50f, .57f, .67f) } };
            GUIStyle nodeInfo = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 11, wordWrap = true, normal = { textColor = selected ? new Color(1f, .88f, .72f) : new Color(.62f, .70f, .79f) } };
            GUI.Label(new Rect(rect.x + 10, rect.y + 12, rect.width - 20, 38), node.displayName, nodeTitle);
            GUI.Label(new Rect(rect.x + 10, rect.y + 53, rect.width - 20, 28), GetStatus(node, selected, available), nodeInfo);

            if (rect.Contains(Event.current.mousePosition)) hoveredNode = node;
            if (available && Event.current.type == EventType.MouseUp && rect.Contains(Event.current.mousePosition))
            {
                Select(node);
                Event.current.Use();
            }
        }
    }

    private string GetStatus(AttackGrowthNode node, bool selected, bool available)
    {
        if (selected && available) return $"획득 {runtime.GetGrowthNodeSelectionCount(node.id)}회 · 추가 선택 가능";
        if (selected) return $"획득 {runtime.GetGrowthNodeSelectionCount(node.id)}회";
        if (available) return "클릭하여 획득";
        return string.Empty;
    }

    private bool CanSelect(AttackGrowthNode node)
    {
        if (runtime.lockedGrowthNodeIds.Contains(node.id)) return false;
        if (runtime.GetGrowthNodeSelectionCount(node.id) >= Mathf.Max(1, node.maxSelectionCount)) return false;
        if (!string.IsNullOrEmpty(node.exclusiveGroup) && runtime.selectedGrowthGroups.Contains(node.exclusiveGroup)) return false;
        if (runtime.level < node.minimumLevel || runtime.bulletCount < node.minimumBulletCount || runtime.ProjectilePierce < node.minimumPierce) return false;
        if (node.requirements != null && node.requirements.Any(requirement => requirement != null && runtime.GetGrowthNodeSelectionCount(requirement.nodeId) < Mathf.Max(1, requirement.selectionCount))) return false;
        if (node.requiredBehaviors != null && node.requiredBehaviors.Any(behavior => !runtime.HasBehavior(behavior))) return false;
        return node.grantedBehaviors == null || node.grantedBehaviors.All(runtime.CanGrantBehavior);
    }

    private void Select(AttackGrowthNode node)
    {
        if (node.modifiers != null)
            foreach (AttackGrowthModifier modifier in node.modifiers)
                ApplyModifier(modifier);
        if (node.grantedBehaviors != null)
            foreach (AttackBehavior behavior in node.grantedBehaviors) runtime.behaviors.Add(behavior);
        runtime.RecordGrowthNodeSelection(node.id);
        if (!string.IsNullOrEmpty(node.exclusiveGroup)) runtime.selectedGrowthGroups.Add(node.exclusiveGroup);
        if (node.lockedNodeIds != null)
            foreach (string id in node.lockedNodeIds.Where(id => !string.IsNullOrEmpty(id))) runtime.lockedGrowthNodeIds.Add(id);
        runtime.level++;
    }

    private void ApplyModifier(AttackGrowthModifier modifier)
    {
        if (modifier == null) return;
        switch (modifier.effect)
        {
            case AttackUpgradeEffect.DamageMultiplier: runtime.damageMultiplier += modifier.value - 1f; break;
            case AttackUpgradeEffect.AttackIntervalMultiplier: runtime.attackIntervalMultiplier += modifier.value - 1f; break;
            case AttackUpgradeEffect.RangeMultiplier: runtime.rangeMultiplier += modifier.value - 1f; break;
            case AttackUpgradeEffect.BulletCount: runtime.bulletCount += Mathf.RoundToInt(modifier.value); break;
            case AttackUpgradeEffect.Pierce: runtime.bulletHP += Mathf.RoundToInt(modifier.value); break;
            case AttackUpgradeEffect.BulletSpeedMultiplier: runtime.bulletSpeedMultiplier += modifier.value - 1f; break;
            case AttackUpgradeEffect.SpriteScaleMultiplier: runtime.attackSpriteScaleMultiplier += modifier.value - 1f; break;
        }
    }

    private void ResetPreview()
    {
        if (attackData == null) return;
        runtime = new AttackRuntimeData(attackData);
    }

    private void DrawTooltip(AttackGrowthNode node)
    {
        Vector2 pointer = Event.current.mousePosition + new Vector2(16f, 16f);
        Rect tooltip = new Rect(Mathf.Min(pointer.x, Screen.width - 330f), Mathf.Min(pointer.y, Screen.height - 115f), 310f, 95f);
        DrawRect(tooltip, new Color(.035f, .06f, .10f, .96f));
        DrawOutline(tooltip, new Color(.36f, .47f, .61f));
        GUIStyle style = new GUIStyle(GUI.skin.label) { wordWrap = true, fontSize = 13, normal = { textColor = Color.white } };
        GUI.Label(new Rect(tooltip.x + 10, tooltip.y + 9, tooltip.width - 20, tooltip.height - 18), node.description, style);
    }

    private static void DrawRect(Rect rect, Color color)
    {
        Color previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = previous;
    }

    private static void DrawOutline(Rect rect, Color color)
    {
        DrawRect(new Rect(rect.x, rect.y, rect.width, 2f), color);
        DrawRect(new Rect(rect.x, rect.yMax - 2f, rect.width, 2f), color);
        DrawRect(new Rect(rect.x, rect.y, 2f, rect.height), color);
        DrawRect(new Rect(rect.xMax - 2f, rect.y, 2f, rect.height), color);
    }

    private static void DrawLine(Vector2 from, Vector2 to, Color color, float thickness)
    {
        Matrix4x4 matrix = GUI.matrix;
        float angle = Vector3.Angle(Vector3.right, to - from) * (from.y > to.y ? -1f : 1f);
        float length = (to - from).magnitude;
        GUIUtility.RotateAroundPivot(angle, from);
        DrawRect(new Rect(from.x, from.y - thickness * .5f, length, thickness), color);
        GUI.matrix = matrix;
    }
}
