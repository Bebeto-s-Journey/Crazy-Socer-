
namespace GameplayEllements.Goal
{
    using UnityEngine;
    using Manager_;
    public enum GoalOwner
    {
        Red,
        Blue
    }
    public class Goal : MonoBehaviour
    {
        public GoalOwner owner;

        [SerializeField] private Rigidbody2D ball_rb;
        public void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Ball"))
            {
                ball_rb.linearVelocity = ball_rb.linearVelocity / 2;
                if (owner == GoalOwner.Red)
                    GameManager.Instance.Ered.OnRedGoal?.Invoke();

               if (owner == GoalOwner.Blue)
                    GameManager.Instance.Eblue.OnBlueGoal?.Invoke();

            }
        }
    }

}
