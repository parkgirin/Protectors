using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Creates one icon-slot prefab per active attack in the GridLayoutGroup on the icons object.
/// </summary>
public sealed class PauseAttackIconGridUI : MonoBehaviour
{
    private const string SlotPrefabResourcePath = "PauseAttackIconSlot";
    private const string IconGridObjectName = "Icons";
    private const string AttackInfoTextObjectName = "SelectedAttackInfoText";

    private readonly List<PauseAttackIconSlotUI> slots = new List<PauseAttackIconSlotUI>();
    private GridLayoutGroup grid;
    private PauseAttackIconSlotUI selectedSlot;
    private TMP_Text attackInfoLabel;

    private void Awake()
    {
        FindGrid();
        FindDetailLabels();
    }

    private void OnEnable()
    {
        ClearDetails();
        Refresh();
    }

    public void Refresh()
    {
        if (grid == null && !FindGrid()) return;
        if (StageManager.Instance == null || StageManager.Instance.context == null) return;

        List<AttackRuntimeData> attacks = StageManager.Instance.context.RuntimeAttacks;
        while (slots.Count < attacks.Count)
        {
            PauseAttackIconSlotUI slot = CreateSlot();
            if (slot == null) return;
            slots.Add(slot);
        }

        for (int i = 0; i < slots.Count; i++)
        {
            bool visible = i < attacks.Count;
            slots[i].gameObject.SetActive(visible);
            if (visible) slots[i].Bind(attacks[i]);
        }

    }

    private bool FindGrid()
    {
        foreach (GridLayoutGroup candidate in GetComponentsInChildren<GridLayoutGroup>(true))
        {
            if (candidate.name == IconGridObjectName)
            {
                grid = candidate;
                return true;
            }
        }
        return false;
    }

    private PauseAttackIconSlotUI CreateSlot()
    {
        GameObject prefab = Resources.Load<GameObject>(SlotPrefabResourcePath);
        if (prefab == null)
        {
            Debug.LogError($"Missing Resources/{SlotPrefabResourcePath} prefab for the pause attack grid.", this);
            return null;
        }

        GameObject slotObject = Instantiate(prefab, grid.transform);
        slotObject.name = "ActiveAttackIconSlot";

        PauseAttackIconSlotUI slot = slotObject.GetComponent<PauseAttackIconSlotUI>();
        if (slot == null)
        {
            slot = slotObject.AddComponent<PauseAttackIconSlotUI>();
        }
        slot.Selected += SelectSlot;
        return slot;
    }

    private void SelectSlot(PauseAttackIconSlotUI slot)
    {
        if (selectedSlot == slot) return;
        if (selectedSlot != null) selectedSlot.SetSelected(false);
        selectedSlot = slot;
        if (selectedSlot == null) return;

        selectedSlot.SetSelected(true);
        ShowDetails(selectedSlot.Attack);
    }

    private void FindDetailLabels()
    {
        Transform infoText = FindDescendant(transform, AttackInfoTextObjectName);
        attackInfoLabel = infoText != null
            ? infoText.GetComponent<TMP_Text>() ?? infoText.GetComponentInChildren<TMP_Text>(true)
            : null;
    }

    private static Transform FindDescendant(Transform root, string targetName)
    {
        if (root.name == targetName) return root;
        foreach (Transform child in root)
        {
            Transform found = FindDescendant(child, targetName);
            if (found != null) return found;
        }
        return null;
    }

    private void ClearDetails()
    {
        if (attackInfoLabel == null) FindDetailLabels();
        if (attackInfoLabel != null) attackInfoLabel.text = string.Empty;
        if (selectedSlot != null) selectedSlot.SetSelected(false);
        selectedSlot = null;
    }

    private void ShowDetails(AttackRuntimeData attack)
    {
        if (attack == null) return;
        if (attackInfoLabel == null) FindDetailLabels();

        AttackDataSO source = attack.source;
        if (attackInfoLabel == null) return;
        string attackName = source != null && !string.IsNullOrWhiteSpace(source.attackName)
            ? source.attackName
            : "공격";
        string description = source != null ? source.description : string.Empty;
        attackInfoLabel.text = $"{attackName}\n{description}\n\n" +
                               $"Lv. {attack.level} · 피해 {attack.EffectiveDamage:0.#}\n" +
                               $"간격 {attack.EffectiveAttackInterval:0.##}초 · 사거리 {attack.EffectiveRange:0.#}";
    }
}

/// <summary>
/// Reusable prefab item containing a border and icon. Detail text remains in the
/// scene-authored SelectedAttackInfoText TMP and is populated on click.
/// </summary>
[DisallowMultipleComponent]
public sealed class PauseAttackIconSlotUI : MonoBehaviour, IPointerClickHandler
{
    private Image background;
    private Image icon;
    private PaletteColorApplicator backgroundPalette;
    private PaletteColor baseBackgroundColor;
    private AttackRuntimeData attack;

    public event Action<PauseAttackIconSlotUI> Selected;
    public AttackRuntimeData Attack => attack;

    private void Awake() => CacheVisuals();

    public void Bind(AttackRuntimeData runtimeAttack)
    {
        if (!CacheVisuals()) return;
        attack = runtimeAttack;

        AttackDataSO source = attack != null ? attack.source : null;
        Sprite sprite = source != null && source.icon != null ? source.icon : source != null ? source.attackSprite : null;
        icon.sprite = sprite;
        icon.enabled = sprite != null;
        icon.raycastTarget = false;
    }

    public void SetSelected(bool selected)
    {
        if (!CacheVisuals()) return;
        backgroundPalette.ColorRole = selected ? PaletteColor.StageRedBright : baseBackgroundColor;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left) Selected?.Invoke(this);
    }

    private bool CacheVisuals()
    {
        if (background == null) background = GetComponent<Image>();
        if (icon == null) icon = FindChildComponent<Image>("AttackIconImage");
        if (backgroundPalette == null)
        {
            backgroundPalette = GetComponent<PaletteColorApplicator>();
            if (backgroundPalette != null) baseBackgroundColor = backgroundPalette.ColorRole;
        }
        if (background == null || icon == null || backgroundPalette == null)
        {
            Debug.LogError("[PauseAttackIconSlotUI] PauseAttackIconSlot 프리팹에 루트 Image, PaletteColorApplicator, AttackIconImage가 필요합니다.", this);
            return false;
        }
        return true;
    }

    private T FindChildComponent<T>(string childName) where T : Component
    {
        Transform child = transform.Find(childName);
        return child != null ? child.GetComponent<T>() : null;
    }
}
