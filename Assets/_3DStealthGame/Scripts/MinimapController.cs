using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MinimapController : MonoBehaviour
{
    public Transform player;                   // Player reference
    public RectTransform mapPanel;             // UI panel for the map
    public RectTransform playerIcon;           // UI icon for the player
    public RectTransform enemyIconPrefab;      // Prefab for enemies
    public float mapScale = 2f;                // Scaling factor
    public float detectionRadius = 20f;        // How far the map tracks

    private List<Transform> enemies = new List<Transform>();
    private List<RectTransform> enemyIcons = new List<RectTransform>();

    void Start()
    {
        // Find all enemies in the scene
        GameObject[] enemyObjects = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject e in enemyObjects)
        {
            enemies.Add(e.transform);

            // Create a dot for them
            RectTransform icon = Instantiate(enemyIconPrefab, mapPanel);
            icon.gameObject.SetActive(true);

            enemyIcons.Add(icon);
        }
    }

    void Update()
    {
        UpdatePlayerIcon();
        UpdateEnemyIcons();
    }

    void UpdatePlayerIcon()
    {
        playerIcon.anchoredPosition = Vector2.zero; // Always center
    }

    void UpdateEnemyIcons()
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            Vector3 diff = enemies[i].position - player.position;

            // Hide if too far
            if (diff.magnitude > detectionRadius)
            {
                enemyIcons[i].gameObject.SetActive(false);
                continue;
            }

            enemyIcons[i].gameObject.SetActive(true);

            enemyIcons[i].anchoredPosition = new Vector2(
                diff.x * mapScale,
                diff.z * mapScale
            );
        }
    }
}
