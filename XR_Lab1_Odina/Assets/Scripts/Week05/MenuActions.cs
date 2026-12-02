using UnityEngine;
using UnityEngine.SceneManagement;

// Week 5, Session 2 — Task 2 (code given in the lab sheet).
public class MenuActions : MonoBehaviour
{
    public Renderer targetRenderer;
    public GameObject spawnPrefab;
    public Transform spawnPoint;

    public void ChangeColor()
    {
        if (targetRenderer != null)
        {
            targetRenderer.material.color = Random.ColorHSV();
        }
    }

    public void SpawnObject()
    {
        if (spawnPrefab != null && spawnPoint != null)
        {
            Instantiate(spawnPrefab, spawnPoint.position, Quaternion.identity);
        }
    }

    public void ResetScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
