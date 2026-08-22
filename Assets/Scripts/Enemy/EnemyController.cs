using System;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyController : MonoBehaviour
{
    private NavMeshAgent agent;
    private Animator anim;
    private Transform player;
    private float attackTimer;
    private float currentHealth;

    [SerializeField] private EnemyDefinition definition;
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private GameObject deathEffect;

    public WordPair AssignedWord { get; private set; }
    public EnemyDefinition Definition => definition;

    public event Action<EnemyController> OnKilled;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
    }

    private void OnEnable()
    {
        player = GameObject.FindWithTag("Player")?.transform;
        if (definition != null)
            ApplyDefinition();
        attackTimer = 0f;

        if (agent != null)
            agent.avoidancePriority = UnityEngine.Random.Range(30, 70);
    }

    public void ApplyDefinition()
    {
        currentHealth = definition.Health;
        if (agent != null)
            agent.speed = definition.Speed;
    }

    public void SetDefinition(EnemyDefinition def)
    {
        definition = def;
        ApplyDefinition();
    }

    private void Update()
    {
        if (player == null) return;

        var distance = Vector3.Distance(transform.position, player.position);

        if (distance <= 2f)
        {
            agent.isStopped = true;
            if (anim != null) anim.SetFloat("speed", 0f);

            attackTimer += Time.deltaTime;
            if (attackTimer >= definition.AttackInterval)
            {
                Attack();
                attackTimer = 0f;
            }
        }
        else
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
            if (anim != null) anim.SetFloat("speed", agent.velocity.magnitude > 0.1f ? 1f : 0f);
        }
    }

    private void Attack()
    {
        if (anim != null) anim.SetTrigger("attack");

        var playerHealth = player.GetComponent<PlayerHealthController>();
        if (playerHealth != null)
            playerHealth.TakeDamage(definition.AttackDamage);
    }

    public void AssignWord(WordPair word) => AssignedWord = word;
    public void ClearWord() => AssignedWord = null;

    public void Kill()
    {
        if (deathEffect != null)
        {
            var particles = Instantiate(deathEffect, transform.position, Quaternion.identity);
            Destroy(particles, 1.5f);
        }

        if (deathSound != null)
            AudioSource.PlayClipAtPoint(deathSound, transform.position);

        OnKilled?.Invoke(this);
        gameObject.SetActive(false);
    }
}
