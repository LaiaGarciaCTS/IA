using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    //Listado de estados, en vez de número se ponen nombres o acciones, pero realmente es como si fueran números; patrolling = 0, chasing = 1, attacking = 2
    public enum States
    {
        Patrolling,
        Chasing,
        Attacking
    }

    //Se almacena el estado en el que está actualmente
    public States currentState;

    //Puntos de patrulla
    [SerializeField]private Transform[] _patrolPoints;
    //Para que vaya al punto que queremos que vaya
    [SerializeField]private int _patrolIndex;

    private NavMeshAgent _agent;
    

    void Awake()
    {
        _agent = GetComponent<NavMeshAgent>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentState = States.Patrolling;
        SetRandomPatrolPoint();
    }

    // Update is called once per frame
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
            case States.Attacking:
                Attack();
                break;
        }
    }

    void Patrol()
    {
        if(_agent.remainingDistance < 0.5f)
        {
            SetRandomPatrolPoint();
        }
    }

    void Chase()
    {

    }

    void Attack()
    {

    }

    void SetRandomPatrolPoint()
    {
        _patrolIndex = Random.Range(0, _patrolPoints.Length);
        _agent.SetDestination(_patrolPoints[_patrolIndex].position);

    }
}
