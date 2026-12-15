using System.Collections;
using UnityEngine;

public class SparkShit : MonoBehaviour
{
    [Header("Parallel Arrays (Index i matches across all fields)")]
    [SerializeField] private GameObject[] gameObjects;
    [SerializeField] private GameObject[] windupIndicators; // Optional telegraph shown at the bottom of gameObjects[i]
    [SerializeField] private float[] windups;
    [SerializeField] private float[] durations;
    [SerializeField] private float[] cooldowns;

    void Start()
    {
        for (int i = 0; i < gameObjects.Length; i++)
        {
            if (gameObjects[i] == null) continue;

            // Ensure both start disabled before the cycle begins
            gameObjects[i].SetActive(false);
            if (HasValidIndicator(i))
            {
                windupIndicators[i].SetActive(false);
            }

            StartCoroutine(SparkRoutine(i));
        }
    }

    private IEnumerator SparkRoutine(int index)
    {
        // Safely read values at matching index (defaults to 0 if an array is shorter)
        float windup = index < windups.Length ? windups[index] : 0f;
        float duration = index < durations.Length ? durations[index] : 1f;
        float cooldown = index < cooldowns.Length ? cooldowns[index] : 1f;

        while (true)
        {
            // 1. WINDUP: Show indicator at the bottom of gameObjects[index]
            if (windup > 0f)
            {
                if (HasValidIndicator(index))
                {
                    PositionAtBottom(windupIndicators[index], gameObjects[index]);
                    windupIndicators[index].SetActive(true);
                }

                yield return new WaitForSeconds(windup);

                if (HasValidIndicator(index))
                {
                    windupIndicators[index].SetActive(false);
                }
            }

            // 2. ACTIVE: Enable the main GameObject for duration
            gameObjects[index].SetActive(true);
            yield return new WaitForSeconds(duration);

            // 3. COOLDOWN: Disable the main GameObject and wait cooldown
            gameObjects[index].SetActive(false);
            yield return new WaitForSeconds(cooldown);
        }
    }

    private bool HasValidIndicator(int index)
    {
        return windupIndicators != null && index < windupIndicators.Length && windupIndicators[index] != null;
    }

    private void PositionAtBottom(GameObject indicator, GameObject target)
    {
        Collider2D col = target.GetComponent<Collider2D>();
        if (col != null)
        {
            // Places the indicator at the bottom-center edge of the target's Collider2D
            indicator.transform.position = new Vector3(col.bounds.center.x, col.bounds.min.y, indicator.transform.position.z);
            return;
        }

        SpriteRenderer sr = target.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            // Fallback to SpriteRenderer bottom-center if no Collider2D is attached
            indicator.transform.position = new Vector3(sr.bounds.center.x, sr.bounds.min.y, indicator.transform.position.z);
        }
    }
}