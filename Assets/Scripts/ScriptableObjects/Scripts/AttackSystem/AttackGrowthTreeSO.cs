using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Attack Growth Tree", menuName = "Game/Attack Growth Tree")]
public class AttackGrowthTreeSO : ScriptableObject
{
    [Tooltip("선택 조건을 만족한 노드 중 최대 세 개를 무작위로 표시합니다.")]
    public List<AttackGrowthNode> nodes = new List<AttackGrowthNode>();
}

[System.Serializable]
public class AttackGrowthNode
{
    public string id;
    public string displayName;
    [TextArea] public string description;
    public List<AttackGrowthModifier> modifiers = new List<AttackGrowthModifier>();

    [Header("그래프 편집")]
    [Tooltip("임시 그래프 화면의 가로 단계입니다. Auto는 현재 조건과 행동 태그로 적절한 단계를 추론합니다.")]
    public AttackGrowthNodeStage graphStage = AttackGrowthNodeStage.Auto;
    [Tooltip("같은 단계 안에서 묶어 볼 분기 이름입니다. 예: 공통, 합체, 파편, 대형, 폭발, 최종")]
    public string graphLane = "";

    [Header("선택 조건")]
    [Min(0)] public int minimumLevel;
    [Min(0)] public int minimumBulletCount;
    [Min(0)] public int minimumPierce;
    [Min(1)] public int maxSelectionCount = 1;
    public List<AttackGrowthRequirement> requirements = new List<AttackGrowthRequirement>();
    public List<AttackBehavior> requiredBehaviors = new List<AttackBehavior>();

    [Header("선택 결과")]
    public List<AttackBehavior> grantedBehaviors = new List<AttackBehavior>();
    public List<string> lockedNodeIds = new List<string>();
    public string exclusiveGroup;
}

/// <summary>
/// 카드의 등장 순서와 별개로, 성장 그래프에서 노드를 읽는 순서를 지정한다.
/// 기획자는 필요할 때 Auto 대신 명시적 단계를 선택해 배치를 고정할 수 있다.
/// </summary>
public enum AttackGrowthNodeStage
{
    Auto = -1,
    Foundation = 0,
    Preparation = 1,
    Branch = 2,
    BranchUpgrade = 3,
    Advanced = 4,
    Final = 5
}

[System.Serializable]
public class AttackGrowthModifier
{
    public AttackUpgradeEffect effect;
    public float value = 1f;
}

[System.Serializable]
public class AttackGrowthRequirement
{
    public string nodeId;
    [Min(1)] public int selectionCount = 1;
}

public enum AttackUpgradeEffect
{
    DamageMultiplier,
    AttackIntervalMultiplier,
    RangeMultiplier,
    BulletCount,
    Pierce,
    BulletSpeedMultiplier,
    SpreadAngle,
    SpriteScaleMultiplier,
    MergeDamageCoefficient,
    FragmentCount,
    FragmentDamageRatio,
    FragmentPierce,
    ExplosionDamageRatio,
    ExplosionRadiusMultiplier,
    LifeStealRatio,
    CriticalChance,
    CriticalDamageMultiplier,
    FragmentChance,
    FragmentCountVariance,
    FragmentExplosionChance
}

public enum AttackBehavior
{
    RapidFire,
    MergeProjectiles,
    FragmentOnHit,
    LargeProjectile,
    ExplodeOnHit,
    HomingFragment,
    FragmentExplosion,
    LingeringFire,
    GiantMergedProjectile,
    MergedFragmentProjectile,
    ChainExplosionProjectile,
    SiegeMergedProjectile
}
