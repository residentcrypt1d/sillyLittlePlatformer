using UnityEngine;

public class Enemy : MonoBehaviour
{
   public float speed = 2f;
   public Transform[] waypoints; // referencing points i set in the editor

   private int i;
   private SpriteRenderer myRenderer;

   void Start()
   {
      myRenderer =  GetComponent<SpriteRenderer>();
   }

   void Update()
   {
      if (Vector2.Distance(transform.position, waypoints[i].position) < 0.25f)
      {
         i++;
         if (i == waypoints.Length)
         {
            i = 0;
         }
      }

      transform.position = Vector2.MoveTowards(transform.position, waypoints[i].position, speed * Time.deltaTime);
      myRenderer.flipX = (transform.position.x - waypoints[i].position.x) < 0f;
   }
}
