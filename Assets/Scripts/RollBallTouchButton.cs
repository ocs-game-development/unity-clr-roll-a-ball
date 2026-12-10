using UnityEngine;
using UnityEngine.EventSystems;

public class RollBallTouchButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] RollABallController controller;
    [SerializeField] Vector2 direction;
    bool held;
    public void Bind(RollABallController target, Vector2 moveDirection){controller=target;direction=moveDirection;}
    public void OnPointerDown(PointerEventData eventData){if(held)return;held=true;if(controller)controller.SetTouchDirection(direction,true);}
    public void OnPointerUp(PointerEventData eventData){Release();}
    public void OnPointerExit(PointerEventData eventData){Release();}
    void OnDisable(){Release();}
    void Release(){if(!held)return;held=false;if(controller)controller.SetTouchDirection(direction,false);}
}