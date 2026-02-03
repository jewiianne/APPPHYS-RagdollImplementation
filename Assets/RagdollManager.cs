using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RagdollManager : MonoBehaviour
{
    public Animator animator;
    private bool isIdle = true;

    void Update()
    {
        // Toggle idle animation
        if (Input.GetMouseButtonDown(0))
        {
            isIdle = !isIdle;
            animator.SetBool("IsIdle", isIdle);
        }
    }
}

