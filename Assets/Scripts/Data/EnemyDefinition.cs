using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Game/Enemy Definition")]
public class EnemyDefinition : ScriptableObject
{
    public float Speed = 3.5f;
    public float Health = 10f;
    public float AttackDamage = 10f;
    public float AttackInterval = 2f;
    public GameObject Prefab;
}
