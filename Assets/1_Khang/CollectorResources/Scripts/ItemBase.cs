using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemBase : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private void OnEnable()
    {
        if (animator != null)
        {
            animator.Play("Appear", 0, 0);
        }
    }
        
}
