using UnityEngine;
using UnityEngine.AI;

public class NPCContoroller : MonoBehaviour
{
    [SerializeField] GameObject Player;
    NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(transform.position,Player.transform.position);
        Debug.Log(distance);
        if(distance < 5)
        {
            agent.destination = Player.transform.position;

        }
    }
}
