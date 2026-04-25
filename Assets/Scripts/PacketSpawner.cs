using UnityEngine;
using TMPro;
using System.Collections;

public class PacketSpawner : MonoBehaviour
{
    [Header("Phase Settings")]
    public int currentPhase = 1;

    public float phase1SpawnInterval = 2f;
    public float phase2SpawnInterval = 1.5f;
    public float phase3SpawnInterval = 1.1f;

    public bool creativeUnlocked;
    public Packet packetPrefab;
    public Transform[] spawnPoints;
    public Node[] nodes;

    public TextMeshProUGUI panicText;

    public float spawnInterval = 1.5f;
    public float panicEverySeconds = 20f;
    public int panicPacketCount = 8;

    private float timer;
    private float panicTimer;

    private void Update()
    {
        timer += Time.deltaTime;
        panicTimer += Time.deltaTime;
        UpdatePhaseSettings();
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnRandomPacket();
        }

        if (panicTimer >= panicEverySeconds)
        {
            panicTimer = 0f;
            StartCoroutine(PanicWave());
        }
    }

    private void SpawnRandomPacket()
    {
        Transform randomSpawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Packet packet = Instantiate(packetPrefab, randomSpawn.position, Quaternion.identity);

        int maxType = creativeUnlocked ? 4 : 3;
        packet.type = (Packet.PacketType)Random.Range(0, maxType);

        Node randomNode = nodes[Random.Range(0, nodes.Length)];
        packet.SetTarget(randomNode);
    }

    private IEnumerator PanicWave()
    {
        if (panicText != null)
            panicText.gameObject.SetActive(true);

        for (int i = 0; i < panicPacketCount; i++)
        {
            Transform randomSpawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Packet packet = Instantiate(packetPrefab, randomSpawn.position, Quaternion.identity);

            packet.type = Packet.PacketType.Emotion;

            Node randomNode = nodes[Random.Range(0, nodes.Length)];
            packet.SetTarget(randomNode);

            yield return new WaitForSeconds(0.15f);
        }

        yield return new WaitForSeconds(1f);

        if (panicText != null)
            panicText.gameObject.SetActive(false);
    }
    public void SpawnEmotionBurst(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Transform randomSpawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Packet packet = Instantiate(packetPrefab, randomSpawn.position, Quaternion.identity);

            packet.type = Packet.PacketType.Emotion;
            packet.speed *= 1.3f;

            Node randomNode = nodes[Random.Range(0, nodes.Length)];
            packet.SetTarget(randomNode);
        }
    }
    public void SetPhase(int phase)
    {
        currentPhase = phase;
    }

    private void UpdatePhaseSettings()
    {
        if (currentPhase == 1)
        {
            spawnInterval = phase1SpawnInterval;
            creativeUnlocked = false;
        }
        else if (currentPhase == 2)
        {
            spawnInterval = phase2SpawnInterval;
            creativeUnlocked = false;
        }
        else
        {
            spawnInterval = phase3SpawnInterval;
            creativeUnlocked = true;
        }
    }
}