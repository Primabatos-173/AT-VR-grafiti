using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.InputSystem;

public class marker2 : MonoBehaviour
{
    [Header("marker properties")]
    public Transform tip;

    public Material drawingMaterial;
    public Material tipMaterial;
    [Range(0.01f, 0.1f)]
    public float penwidth = 0.01f;
    public Color[] penColors;

    [Header("Hands & Grabable")]
    public InputActionProperty rightTrigger;
    public InputActionProperty leftTrigger;

    private LineRenderer currentdrawing;
    private int index;
    private int currentColorIndex;

    private RaycastHit touch;
    private Wall wall;
    private Vector2 touchpos;

    private void Start()
    {
        
        currentColorIndex = 0;
        tipMaterial.color = penColors[currentColorIndex];
    }

    private void Update()
    {
        bool isTriggeredR = rightTrigger.action.IsPressed();
        bool isTriggeredL = leftTrigger.action.IsPressed();

        if (isTriggeredR || isTriggeredL)
        {
            //Debug.Log("pushed");
            Illus();
        }
        else if(currentdrawing != null)
        {
            currentdrawing = null;
        }
        //Testcollide();
    }

    private void Testcollide()
    {
        if(Physics.Raycast(tip.position, transform.up, out touch, 1f))
        {
          if (touch.transform.CompareTag("WallCanvas"))
          {
                Debug.Log("wall touched");
          }
        }
    }

    private void Illus()
    {
        if (Physics.Raycast(tip.position, transform.up, out touch, 0.1f))
        {
            if (touch.transform.CompareTag("WallCanvas"))
            {
                Debug.Log("wall touched");
                if (currentdrawing == null)
                {
                    //will be reworked soon
                    index = 0;
                    currentdrawing = new GameObject().AddComponent<LineRenderer>();
                    currentdrawing.material = drawingMaterial;
                    currentdrawing.startColor = currentdrawing.endColor = penColors[currentColorIndex];
                    currentdrawing.startWidth = currentdrawing.endWidth = penwidth;
                    currentdrawing.positionCount = 1;
                    currentdrawing.alignment = 0;
                    currentdrawing.SetPosition(0, tip.transform.position);
                }
                else
                {
                    var currentPosition = currentdrawing.GetPosition(index);
                    if (Vector3.Distance(currentPosition, tip.transform.position) > 0.01f)
                    {
                        index++;
                        currentdrawing.positionCount = index + 1;
                        currentdrawing.SetPosition(index, tip.transform.position);
                    }
                }
            }
        }
        
        
    }
}
