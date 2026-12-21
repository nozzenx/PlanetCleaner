using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CleanableSpawner : MonoBehaviour
{
    public static CleanableSpawner Instance;

    [SerializeField] private GameObject[] prefabs;

    [SerializeField] private int objectCount = 60;

    [SerializeField] private Vector2 area = new Vector2(55f, 55f);

    [SerializeField] private LayerMask blockedLayers;

    [SerializeField] private float spacing = 2f;

    [SerializeField] private int tryCount = 30;

    [SerializeField] private Image progressFill;

    [SerializeField] private TextMeshProUGUI percentText;

    [SerializeField] private GameObject endScreen;

    private int _cleanedCount;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        Spawn();
        UpdateProgress();
    }

    public void ObjectCleaned()
    {
        _cleanedCount++;
        UpdateProgress();
    }

    private void Spawn()
    {
        for (int i = 0; i < objectCount; i++)
        {
            GameObject prefab = prefabs[Random.Range(0, prefabs.Length)];
            Instantiate(prefab, RandomPosition(), Quaternion.identity);
        }
    }

    private Vector3 RandomPosition()
    {
        for (int i = 0; i < tryCount; i++)
        {
            Vector3 position = RandomPoint();

            if (!Physics.CheckSphere(position, spacing, blockedLayers)) return position;
        }

        return RandomPoint();
    }

    private Vector3 RandomPoint()
    {
        float x = Random.Range(-area.x * 0.5f, area.x * 0.5f);
        float z = Random.Range(-area.y * 0.5f, area.y * 0.5f);
        return new Vector3(x, 0f, z);
    }

    private void UpdateProgress()
    {
        float ratio = (float)_cleanedCount / objectCount;
        progressFill.fillAmount = ratio;
        percentText.text = (int)(ratio * 100) + "%";
        if (ratio >= 1) endScreen.SetActive(true);
    }
}
