using UnityEngine;
using UnityEngine.AI;
/// <summary>
/// Simple enemy AI using NavMeshAgent: follows player, can take cover if available.
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAdvanced : MonoBehaviour
{
    public Transform player;
    NavMeshAgent agent;
    public float chaseDistance = 15f;
    public float shootDistance = 10f;
    public float patrolRadius = 8f;

    void Awake() {
        agent = GetComponent<NavMeshAgent>();
        if (!player && Camera.main) player = Camera.main.transform;
    }

    void Update() {
        if (!player) return;
        float d = Vector3.Distance(transform.position, player.position);
        if (d < chaseDistance) {
            agent.isStopped = false;
            agent.SetDestination(player.position);
            if (d < shootDistance) {
                // stop and face player
                agent.isStopped = true;
                Vector3 dir = (player.position - transform.position); dir.y = 0;
                if (dir.sqrMagnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir), Time.deltaTime * 5f);
                // TODO: trigger shooting
            }
        } else {
            // simple patrol: wander within radius
            if (!agent.pathPending && agent.remainingDistance < 0.5f) {
                Vector3 rand = Random.insideUnitSphere * patrolRadius;
                rand += transform.position;
                NavMeshHit hit;
                if (NavMesh.SamplePosition(rand, out hit, patrolRadius, NavMesh.AllAreas)) {
                    agent.SetDestination(hit.position);
                }
            }
        }
    }
}
