using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif
public class Director : MonoBehaviour {
 public Text scoreText,timerText,levelText,resultText;public GameObject restartButton; public Factory factory;public float duration=60;public bool Playing{get;private set;} int score,level;float remaining;
 void Awake(){
#if ENABLE_INPUT_SYSTEM
 var es=EventSystem.current;
 if(es==null)es=FindFirstObjectByType<EventSystem>();
 if(es==null)es=new GameObject("EventSystem").AddComponent<EventSystem>();
 var old=es.GetComponent<StandaloneInputModule>();if(old!=null){old.enabled=false;Destroy(old);}
 var module=es.GetComponent<InputSystemUIInputModule>();if(module==null)module=es.gameObject.AddComponent<InputSystemUIInputModule>();
 if(module.actionsAsset==null)module.AssignDefaultActions();
#endif
 }
 void Start(){Restart();}
 public void Restart(){factory.Clear();score=0;remaining=duration;level=0;Playing=true;resultText.text="";restartButton.SetActive(false);SetLevel(1);Refresh();}
 void Update(){if(!Playing)return;remaining=Mathf.Max(0,remaining-Time.deltaTime);int next=remaining>duration*2/3?1:remaining>duration/3?2:3;if(next!=level)SetLevel(next);Refresh();if(remaining<=0){Playing=false;factory.Clear();resultText.text="TIME UP!\nFinal score: "+score;restartButton.SetActive(true);}}
 void SetLevel(int n){level=n;factory.Interval=n==1?1.3f:n==2?1f:.7f;factory.Speed=n==1?2.5f:n==2?3.5f:4.5f;factory.BombRate=n==1?.15f:n==2?.25f:.35f;levelText.text="LEVEL "+level;}
 public void AddScore(int points){if(!Playing)return;score+=points;Refresh();}
 void Refresh(){scoreText.text="Score: "+score;timerText.text="Time: "+Mathf.CeilToInt(remaining);}
}
