using UnityEngine;
public class ArcadePaddle : MonoBehaviour {
public Camera view; Rigidbody2D body;float target;
void Awake(){body=GetComponent<Rigidbody2D>();target=transform.position.x;}
void Update(){if(Input.touchCount>0||Input.GetMouseButton(0)){Vector3 p=Input.touchCount>0?(Vector3)Input.GetTouch(0).position:Input.mousePosition;p.z=-view.transform.position.z;target=view.ScreenToWorldPoint(p).x;}else target+=Input.GetAxisRaw("Horizontal")*8*Time.deltaTime;target=Mathf.Clamp(target,-4.45f+transform.localScale.x*.5f,4.45f-transform.localScale.x*.5f);}
void FixedUpdate(){body.MovePosition(new Vector2(target,body.position.y));}
}