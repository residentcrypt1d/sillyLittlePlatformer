using UnityEngine;

public class Enemy : MonoBehaviour
{
   public float speed = 2f; // enemy speed
   
   public Transform[] waypoints; // referencing points i set in the editor
   private int i; // will use this to allow enemy to change direction
   
   private SpriteRenderer myRenderer; // using this variable change the enemy sprite (if it has a sprite)

   void Start()
   {
      myRenderer =  GetComponent<SpriteRenderer>();
   }

   void Update()
   {
      if (Vector2.Distance(transform.position, waypoints[i].position) < 0.25f) // when the enemy gets close to the thing, it'll turn around
      {
         i++;
         if (i == waypoints.Length)
         {
            i = 0;
         }
      }
      transform.position = Vector2.MoveTowards(transform.position, waypoints[i].position, speed * Time.deltaTime); // enemy moves towards waypoint
      myRenderer.flipX = (transform.position.x - waypoints[i].position.x) < 0f; // changing sprite direction
   }
}
