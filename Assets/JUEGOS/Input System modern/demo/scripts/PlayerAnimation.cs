using UnityEngine;
using Modern;

namespace Demo{
    
    [RequireComponent(typeof(Animator))]
    public class PlayerAnimation : MonoBehaviour
    {
        private Animator anim;

        const string AXIS_HORIZONTAL = "Horizontal";
        const string AXIS_VERTICAL = "Vertical";

        void Awake (){
            anim = GetComponent<Animator>();
        }

        void Update(){
        float h = InputManager.GetAxis(AXIS_HORIZONTAL);
        float v = InputManager.GetAxis(AXIS_VERTICAL);

        PlayAnim(h,v);
        }

       public void PlayAnim(float H, float V){

            bool IsWalk = V != 0f; 

            bool IsStafe = H != 0f;
            
            if(V>=0){
                anim.SetBool("IsWalking", IsWalk);
            }
            if(V<=0){
                anim.SetBool("RunBack", IsWalk);
            }
            if(H>=0){
                anim.SetBool("StafeR", IsStafe);
            }
            if(H<=0){
                anim.SetBool("StafeL", IsStafe);
            }

            
            
        }    
    }
}
