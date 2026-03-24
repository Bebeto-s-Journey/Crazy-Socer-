using System;
using System.Collections.Generic;
using UnityEngine;



namespace GameHUB
{

    
    public class PlayerMovement
    {
        
        public static void MovePlayerWithRigidbody(Vector2 moveDirection, Rigidbody2D rb, float moveSpeed)
        {


            rb.linearVelocity = new Vector2(moveDirection.x * moveSpeed, moveDirection.y * moveSpeed);
            

        }
        public static void MovePlayerWithRigidbody(Vector2 moveDirection, Rigidbody rb, float moveSpeed)
        {


            rb.linearVelocity = new Vector3(moveDirection.x * moveSpeed, 0, moveDirection.y * moveSpeed);
            

        }
    }

    public class ExtraUtile : MonoBehaviour
    {

      
       
        public static void FlipeByScale(float movementInput, Transform transform)
        {
             transform.localScale = new Vector3(Mathf.Sign(movementInput) , transform.localScale.y);
        }
        public static void FlipeByDirectionVector( Transform FlipTriggerer, Transform ObjectToFlipe, SpriteRenderer SpriteRenderer)
        {
            Vector2 direction = (FlipTriggerer.position - ObjectToFlipe.position).normalized;

            if(direction.x > 0 )
            {
                SpriteRenderer.flipX = true;
            }
            else
            {
                SpriteRenderer.flipX = false;

            }
           
        }
        public static void FlipeByDirectionVectorScale( Transform FlipTriggerer, Transform ObjectToFlipe)
        {
            Vector2 direction = (FlipTriggerer.position - ObjectToFlipe.position).normalized;

           
               ObjectToFlipe.localScale = new Vector3(Mathf.Sign( -1 * direction.x), ObjectToFlipe.localScale.y);
           
           
        }
    }

    public class Find
    {
         
       
        public static int NumberInScene(string tag)
        {

            if (!string.IsNullOrEmpty(tag))
            {

                GameObject[] _tag = GameObject.FindGameObjectsWithTag(tag);

                return _tag.Length;
            }
            return 0;

        }

        public static GameObject[] Objects(string tag)
        {

            if (!string.IsNullOrEmpty(tag))
            {
                
                GameObject[] gameObject_tag = GameObject.FindGameObjectsWithTag(tag);

                return gameObject_tag;
            }
            
            return null;

        }

        public static GameObject Object(string tag)
        {
            if(!string.IsNullOrEmpty(tag))
            {
                GameObject player = GameObject.FindGameObjectWithTag(tag);
                return player;
            }
            return null;
        }

       
    }
    public class Find<T>
    {
        public static List<T> ListOfComponent(List<Transform> Collection)
        {
            List<T> _sp = new List<T>();

            foreach (var c in Collection)
            {
                c.TryGetComponent(out T spline);
                if (spline == null) throw new Exception($"Car : {c.name} in CarManager dont have specified component");
                _sp.Add(spline);
            }
            return _sp;
        }
        public static List<T> ListOfComponent(List<GameObject> Collection)
        {
            List<T> _sp = new List<T>();

            foreach (var c in Collection)
            {
                c.TryGetComponent(out T spline);
                if (spline == null) throw new Exception($"Car : {c.name} in CarManager dont have specified component");
                _sp.Add(spline);
            }
            return _sp;
        }
       
    }

    public class Mirror
    {    
    
        public static List<Transform> MirrorPositions(List<Transform> myPositions)
        {
            List<Transform> mirror;
            mirror = new List<Transform>();

            if (myPositions.Count == 0) throw new ArgumentNullException("The argument in the methode 'MirrorPositionts' is emty");
            foreach (var c in myPositions)
            {
                GameObject pos = new GameObject("pos");
                pos.transform.position = new Vector3(-c.position.x, c.position.y);


                mirror.Add(pos.transform);
            }
            return mirror;
        }

        public static List<Vector2> MirrorVector2(List<Transform> myPositions)
        {
            List<Vector2> mirror;
            mirror = new List<Vector2>();

            if (myPositions.Count == 0) throw new ArgumentNullException("The argument in the methode 'MirrorPositionts' is emty");
            foreach (var c in myPositions)
            {
                Vector2 pos = new Vector3(-c.position.x, c.position.y);


                mirror.Add(pos);
            }
            return mirror;
        }
        public static List<Vector2> MirrorVector2(List<Vector2> myPositions)
        {
            List<Vector2> mirror;
            mirror = new List<Vector2>();

            if (myPositions.Count == 0) throw new ArgumentNullException("The argument in the methode 'MirrorPositionts' is emty");
            foreach (var c in myPositions)
            {
                Vector2 pos = new Vector3(-c.x, c.y);


                mirror.Add(pos);
            }
            return mirror;
        }
    }


   /* public class Transfer : MonoBehaviour
    {
        public static void Components(GameObject a , GameObject b) 
        {

            // Get all components in a
            Component[] AComponents;
            AComponents = a.GetComponents<Component>();


            // Get all components in b
            Component[] BComponents;
            BComponents = b.GetComponents<Component>();
            //Destroy components in b
            *//*for (int i = 2; i < BComponents.Length; i++)
            {

                Destroy(BComponents[i]);

            }*//*




            // add a components to b 


            AComponents.CopyTo(BComponents, 2);

            


            
        }

      
    }
*/
}
