using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
public class Basket : MonoBehaviour {
 public Director director; public Camera view; public float cell=2f;
 void Update(){
  if(!director.Playing)return;
  Vector3 p=transform.position; Vector2 screen=Vector2.zero; bool pointing=false;
  int dx=0,dz=0;
#if ENABLE_INPUT_SYSTEM
  var keyboard=Keyboard.current;
  if(keyboard!=null){
   if(keyboard.leftArrowKey.wasPressedThisFrame || keyboard.aKey.wasPressedThisFrame)dx--;
   if(keyboard.rightArrowKey.wasPressedThisFrame || keyboard.dKey.wasPressedThisFrame)dx++;
   if(keyboard.upArrowKey.wasPressedThisFrame || keyboard.wKey.wasPressedThisFrame)dz++;
   if(keyboard.downArrowKey.wasPressedThisFrame || keyboard.sKey.wasPressedThisFrame)dz--;
  }
  var touch=Touchscreen.current; var mouse=Mouse.current;
  if(touch!=null && touch.primaryTouch.press.isPressed){pointing=true;screen=touch.primaryTouch.position.ReadValue();}
  else if(mouse!=null && mouse.leftButton.isPressed){pointing=true;screen=mouse.position.ReadValue();}
#elif ENABLE_LEGACY_INPUT_MANAGER
  if(Input.GetKeyDown(KeyCode.LeftArrow)||Input.GetKeyDown(KeyCode.A))dx--;
  if(Input.GetKeyDown(KeyCode.RightArrow)||Input.GetKeyDown(KeyCode.D))dx++;
  if(Input.GetKeyDown(KeyCode.UpArrow)||Input.GetKeyDown(KeyCode.W))dz++;
  if(Input.GetKeyDown(KeyCode.DownArrow)||Input.GetKeyDown(KeyCode.S))dz--;
  if(Input.touchCount>0){pointing=true;screen=Input.GetTouch(0).position;}
  else if(Input.GetMouseButton(0)){pointing=true;screen=Input.mousePosition;}
#endif
  if(pointing && view!=null){Ray ray=view.ScreenPointToRay(screen);if(new Plane(Vector3.up,Vector3.zero).Raycast(ray,out float d)){Vector3 hit=ray.GetPoint(d);p.x=Mathf.Round(hit.x/cell)*cell;p.z=Mathf.Round(hit.z/cell)*cell;}}
  p.x=Mathf.Clamp(p.x+dx*cell,-cell,cell);p.z=Mathf.Clamp(p.z+dz*cell,-cell,cell);transform.position=p;
 }
 void OnTriggerEnter(Collider other){DropItem item=other.GetComponentInParent<DropItem>();if(item!=null && director.Playing && item.Collect()) director.AddScore(item.CompareTag("Bomb")?-2:1);}
}
