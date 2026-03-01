using System.Collections.Generic;
using UnityEngine;

public class SegmentSpawner : MonoBehaviour
{
    public GameObject segmentPrefab;
    public Transform player;
    public float spawnDistance = 20f;
    public float minGap = 4f;
    public float maxGap = 6f;
    public float minHeight = -2f;
    public float maxHeight = 0f;

    private List<GameObject> activeSegments = new List<GameObject>();
    private float lastSegmentX;

    void Start()
    {
        lastSegmentX = player.position.x;
        SpawnInitialSegments();
    }

    void Update()
    {
        if (player.position.x + spawnDistance > lastSegmentX)
        {
            SpawnSegment();
        }

        CleanupSegments();
    }

    void SpawnInitialSegments()
    {
        for (int i = 0; i < 3; i++)
        {
            SpawnSegment();
        }
    }

    void SpawnSegment()
    {
        float gap = Random.Range(minGap, maxGap);
        float height = Random.Range(minHeight, maxHeight);
        Vector3 spawnPos = new Vector3(lastSegmentX + gap, height, 0);
        GameObject newSegment = Instantiate(segmentPrefab, spawnPos, Quaternion.identity);
        activeSegments.Add(newSegment);
        lastSegmentX = spawnPos.x + GetSegmentWidth(newSegment);
    }

    void CleanupSegments()
    {
        for (int i = activeSegments.Count - 1; i >= 0; i--)
        {
            if (activeSegments[i].transform.position.x + GetSegmentWidth(activeSegments[i]) < player.position.x - 1f)
            {
                Destroy(activeSegments[i]);
                activeSegments.RemoveAt(i);
            }
        }
    }

    float GetSegmentWidth(GameObject segment)
    {
        return segment.GetComponent<SpriteRenderer>().bounds.size.x;
    }
}