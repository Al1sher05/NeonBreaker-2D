using UnityEngine;
public class ArcadeBrick:MonoBehaviour{
public int hp=1;
public void Hit(){if(hp<=0)return;if(--hp>0){GetComponent<SpriteRenderer>().color*=.75f;return;}ArcadeAudio.Play(1);ArcadeVisualFX.Burst(transform.position,GetComponent<SpriteRenderer>().color,16,4);if(Random.value<.35f)ArcadeDrop.Spawn(transform.position,GetComponent<SpriteRenderer>().sprite);Destroy(gameObject);}
}