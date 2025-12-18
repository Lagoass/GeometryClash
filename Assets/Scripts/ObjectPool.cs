using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
	public GameObject prefab;
	public int poolSize = 10;
	private Queue<GameObject> pool;
	
	void Start()
	{
			CreatePool();
	}
	
	private void CreatePool()
	{
	    pool = new Queue<GameObject>();
	
	    for (int i = 0; i < poolSize; i++)
	    {
	        GameObject obj = Instantiate(prefab);
	        obj.SetActive(false);
	        pool.Enqueue(obj);
	    }
	}
	
	public GameObject RequestObjectFromPool()
	{
      GameObject obj;
	    if (pool.Count > 0)
	    {
	        obj = pool.Dequeue();
	        obj.SetActive(true);
	        return obj;
	    }
	    
      obj = Instantiate(prefab);
      return obj;
	}
	
	public void ReturnObjectToPool(GameObject obj)
	{
	    obj.SetActive(false);
	    pool.Enqueue(obj);
	}
}