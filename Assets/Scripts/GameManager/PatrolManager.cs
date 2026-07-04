using UnityEngine;

public class PatrolManager : MonoBehaviour
{
   public static PatrolManager instance;

    public Transform[] patrolPoints;

    private void Awake()
    {
        instance = this;
    }
}
