using UnityEngine;
public class Factory : MonoBehaviour {
 public DropItem apple,bomb; public Director director; public float Interval=1.3f,Speed=2.5f,BombRate=.15f; public float cell=2, height=6; float elapsed;
 void Update(){if(!director.Playing)return;elapsed+=Time.deltaTime;if(elapsed<Interval)return;elapsed-=Interval;DropItem item=Instantiate(Random.value<BombRate?bomb:apple,new Vector3(Random.Range(-1,2)*cell,height,Random.Range(-1,2)*cell),Quaternion.identity);item.speed=Speed;}
 public void Clear(){elapsed=0;foreach(DropItem item in FindObjectsByType<DropItem>(FindObjectsSortMode.None))Destroy(item.gameObject);}
}
