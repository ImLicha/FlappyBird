using UnityEngine;
using UnityEngine.Pool;

public class PipeManager : MonoBehaviour
{
    [SerializeField] private bool collectionCheck = true;
    [SerializeField] private int defaultCapacity = 20;
    [SerializeField] private int maxSize = 100;
    [SerializeField] private Pipes pipePrefab;
    [SerializeField] private Transform despawnPoint;

    private ObjectPool<Pipes> objectPool;

    private void Awake()
    {
        objectPool = new ObjectPool<Pipes>(
            CreatePipe,
            OnGetFromPool,
            OnReleaseToPool,
            OnDestroyPooledObject,
            collectionCheck,
            defaultCapacity,
            maxSize);
    }

    private Pipes CreatePipe()
    {
        Pipes pipeInstance = Instantiate(pipePrefab);
        pipeInstance.ObjectPool = objectPool;
        return pipeInstance;
    }

    private void OnGetFromPool(Pipes pooledObject)
    {
        pooledObject.gameObject.SetActive(true);
        pooledObject.despawnPoint = despawnPoint; // ustaw punkt despawnu
    }

    private void OnReleaseToPool(Pipes pooledObject)
    {
        pooledObject.gameObject.SetActive(false);
    }

    private void OnDestroyPooledObject(Pipes pooledObject)
    {
        Destroy(pooledObject.gameObject);
    }

    // przykład wywołania spawnu
    private void Start()
    {
        InvokeRepeating(nameof(SpawnPipe), 1f, 5f);
    }

    private void SpawnPipe()
    {
        Pipes newPipe = objectPool.Get();
        newPipe.transform.position = new Vector3(10f, Random.Range(-7.5f, 0.3f), 0f);
    }
}
