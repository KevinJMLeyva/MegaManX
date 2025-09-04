using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject[] enemyPrefabs;
    [SerializeField] Transform[] enemySpawns;
    [SerializeField] int EnemiesByLevel = 3;
    [SerializeField] int currentLevel = 0;
    [SerializeField] GameObject BackGround;

    private int enemiesSpawned = 0;

    public static GameManager instance { get; private set; }


    void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        LevelLoader();
        SpawnEnemis();
    }

    private void LevelLoader()
    {
        string path = $"Graphics/Backgrounds/Level{currentLevel}";

        SpriteRenderer[] backgroundRenderers = BackGround.GetComponentsInChildren<SpriteRenderer>();

        for (int i = 0; i < backgroundRenderers.Length; i++)
        {
            Sprite newSprite = Resources.Load<Sprite>($"{path}/{i}");
            if (newSprite != null)
            {
                backgroundRenderers[i].sprite = newSprite;
            }
            else
            {
                Debug.LogWarning($"No se contró el sprite en: Resources/{path}/{i}");
            }
        }

    }

    private void SpawnEnemis()
    {
        GameObject[] existingEnemies = GameObject.FindGameObjectsWithTag("Enemy");

        if (existingEnemies.Length > 0)
        {
            return;
        }

        for (int i = 0; i < EnemiesByLevel && enemiesSpawned < EnemiesByLevel; i++)
        {
            int enemyIndex = Random.Range(0, enemyPrefabs.Length);

            GameObject enemy = Instantiate(enemyPrefabs[enemyIndex], enemySpawns[i].position,
                Quaternion.identity);
            enemiesSpawned++;
        }
    }
}
