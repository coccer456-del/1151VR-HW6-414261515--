using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class DropItem : MonoBehaviour {
 public float speed=3; private bool collected; private Rigidbody body;
 void Awake(){body=GetComponent<Rigidbody>();body.useGravity=false;body.isKinematic=true;}
 void FixedUpdate(){body.MovePosition(body.position+Vector3.down*speed*Time.fixedDeltaTime);if(body.position.y< -2)Destroy(gameObject);}
 public bool Collect(){if(collected)return false;collected=true;Destroy(gameObject);return true;}
}
