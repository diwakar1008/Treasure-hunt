using UnityEngine;

[CreateAssetMenu(fileName = "EnemyConfig", menuName = "Scriptable Objects/EnemyConfig")]
public class EnemyData : ScriptableObject
{
    public int MaxHP;
    public int DmgPerHit;
    public float PatrolSpeed;
    public float ChaseSpeed;
    public float AttackInterval;
}
