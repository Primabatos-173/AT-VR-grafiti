using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class marker : MonoBehaviour
{
    public Transform _tip;
    public int pensize = 5;

    private Renderer _renderer;
    private Color[] _colors;
    private float tipheight;

    private RaycastHit touch;
    private Wall wall;
    private Vector2 touchpos;
    private Vector2 lastTouchPos;
    private bool touchedlastFrame;
    private Quaternion lastRot;
    

    void Start()
    {
        _renderer = _tip.GetComponent<Renderer>();
        _renderer = GetComponent<Renderer>();
        _colors = Enumerable.Repeat(_renderer.material.color, pensize * pensize).ToArray();
        tipheight = _tip.localScale.y;
    }

    // Update is called once per frame
    void Update()
    {
      Illus();
    }

    private void Illus()
    {
        if (Physics.Raycast(_tip.position, transform.up, out touch, tipheight))
        {
            if(touch.transform.CompareTag("WallCanvas"))
            {
                if(wall == null)
                {
                    wall = touch.transform.GetComponent<Wall>();
                }

                touchpos = new Vector2(touch.textureCoord.x, touch.textureCoord.y);

                var x = (int)(touchpos.x * wall.textureSize.x - (pensize / 2));
                var y = (int)(touchpos.y * wall.textureSize.y - (pensize / 2));

                if (y < 0 || y > wall.textureSize.y || x < 0 || x > wall.textureSize.x) return;

                if(touchedlastFrame)
                {
                    
                    wall.texture.SetPixels(x, y, pensize, pensize, _colors);

                    for (float f = 0.01f; f < 1.00f; f += 0.01f)
                    {
                        var lerpX = (int)Mathf.Lerp(lastTouchPos.x, x, f);
                        var lerpY = (int)Mathf.Lerp(lastTouchPos.x, x, f);
                        wall.texture.SetPixels(lerpX, lerpY, pensize, pensize, _colors);
                    }
                }

                transform.rotation = lastRot;

                wall.texture.Apply();
            }

            //lastRot = new Vector2(x, y);
            lastRot = transform.rotation;
            touchedlastFrame = true;
            return;
        }

        wall = null;
        touchedlastFrame = false;
    }

    


}
