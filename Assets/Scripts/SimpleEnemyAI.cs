using UnityEngine;
using UnityEngine.AI;
public class SimpleEnemyAI : MonoBehaviour {
    public NavMeshAgent agent;
    public Transform[] patrolPoints;
    int current = 0;
    public Transform player;
    public float chaseDistance = 12f;
    void Start(){ agent = GetComponent<NavMeshAgent>(); }
    void Update(){
        if(player==null) return;
        float dist = Vector3.Distance(transform.position, player.position);
        if(dist < chaseDistance) { agent.SetDestination(player.position); }
        else {
            if(!agent.pathPending && agent.remainingDistance < 0.5f){
                agent.SetDestination(patrolPoints[current].position);
                current = (current + 1) % patrolPoints.Length;
            }
        }
    }
}
