using UnityEngine;

public class AssistantSpawn : MonoBehaviour
{
    public GameObject assistant; 
    public Transform player;          

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (assistant != null && player != null)
            {
                Vector3 spawnPos = player.position + player.right * 1f; // 1 unit to the right
                Instantiate(assistant, spawnPos, Quaternion.identity);

            }
        }
    }
}

