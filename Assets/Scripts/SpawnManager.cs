using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public List<GameObject> npc = new List<GameObject>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Instantiate(npc[0], new Vector3(Random.Range(-5f, 10f), 0.5f, -20f), npc[0].transform.rotation);
        StartCoroutine(SpawnStudents());
    }

    IEnumerator SpawnStudents()
    {
        for (int i = 1; i < npc.Count; i++)
        {
            yield return new WaitForSeconds(5f);
            Instantiate(npc[i], new Vector3(Random.Range(-5f, 10f), 0.5f, -20f), npc[i].transform.rotation);
        }
    }
}
