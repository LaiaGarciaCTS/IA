using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    //Listado de estados, en vez de número se ponen nombres o acciones, pero realmente es como si fueran números; patrolling = 0, chasing = 1, searching = 2, attacking = 3
    public enum States
    {
        Patrolling,
        Chasing,
        Searching,
        Attacking
    }

    //Se almacena el estado en el que está actualmente
    public States currentState;

    private NavMeshAgent _agent;

    //Puntos de patrulla
    [SerializeField]private Transform[] _patrolPoints;
    //Para que vaya al punto que queremos que vaya
    [SerializeField]private int _patrolIndex;

    //Area y tamaño de la area de patrulla
    [SerializeField]private Transform _patrolAreaCenter;
    [SerializeField]private Vector2 _partolAreaSize;

    //Para almacenar al jugador
    private Transform _playerTransform;

    //Campo de visión del enemigo (para que el enemigo vea al jugador)
    [SerializeField]private float _detectionRange = 2;

    //Para que cuando el enemigo pierda de vista al jugador, no se vaya a su posición, sino que siga mirando a ver si está el jugador
    private float _searchTimer;
    [SerializeField]private float _searchWaitTime = 15f;
    [SerializeField]private float _searchRadius = 5f;
    private Vector3 _playerLasPositionKnow;

    
    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();

        _playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Start()
    {
        currentState = States.Patrolling;
        SetRandomPatrolPoint();
    }

    void Update()
    {
        switch (currentState)
        {
            case States.Patrolling:
                Patrol();
                break;
            case States.Chasing:
                Chase();
                break;
            case States.Searching:
                Search();
                break;
            case States.Attacking:
                Attack();
                break;
        }
    }

    void Patrol()
    {
        if(PlayerOnRange())
        {
            currentState = States.Chasing;
        }

        if(_agent.remainingDistance < 0.5f)
        {
            //SetRandomPatrolPoint();
            SetRandomAreaPoint();
        }
    }

    void Chase()
    {
        if(PlayerOnRange())
        {
            currentState = States.Searching;
        }

        _agent.SetDestination(_playerTransform.position);
    }

    void Search()
    {
        _searchTimer += Time.deltaTime;

        if(_searchTimer < _searchWaitTime)
        {
            if(_agent.remainingDistance < 0.5f)
            {
                SetRandomSearchPoint(_playerLasPositionKnow, _searchRadius);
            }
        }
        else
        {
            currentState = States.Patrolling;
        }
    }

    void Attack()
    {

    }

    void SetRandomPatrolPoint()
    {
        _patrolIndex = Random.Range(0, _patrolPoints.Length);
        _agent.SetDestination(_patrolPoints[_patrolIndex].position);

    }

    void SetRandomAreaPoint()
    {
        float RandomX = Random.Range(- _partolAreaSize.x / 2, _partolAreaSize.x / 2);
        float RandomY = Random.Range(- _partolAreaSize.y / 2, _partolAreaSize.y / 2);

        Vector3 RandomPoint = new Vector3(_patrolAreaCenter.position.x + RandomX, _patrolAreaCenter.position.y, _patrolAreaCenter.position.z + RandomY);

        _agent.SetDestination(RandomPoint);
    }

    bool PlayerOnRange()
    {
        return Vector3.Distance(transform.position, _playerTransform.position) < _detectionRange;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawWireCube(_patrolAreaCenter.position, new Vector3(_partolAreaSize.x, 2, _partolAreaSize.y));

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, _detectionRange);
    }

    //En esfera
    void SetRandomSearchPoint(Vector3 center, float radius)
    {
        Vector3 randomPoint = center + Random.insideUnitSphere * radius;

        NavMeshHit hit;
        if(NavMesh.SamplePosition(randomPoint, out hit, 4, NavMesh.AllAreas))
        {
            _agent.SetDestination(hit.position);
        }
    }
}
