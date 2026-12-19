using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    public static CarSpawner Instance;

    [SerializeField] private Vehicle car;

    private void Awake()
    {
        Instance = this;
        car.gameObject.SetActive(false);
    }

    public void Spawn()
    {
        car.Exit();

        car.transform.position = transform.position;
        car.transform.rotation = transform.rotation;
        car.gameObject.SetActive(true);
    }
}
