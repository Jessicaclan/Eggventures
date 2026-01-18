using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ColorHexUtility;

public class LineRend : MonoBehaviour
{
    private LineRenderer _lineRenderer;
    [SerializeField] private GameObject _playerOne;
    [SerializeField] private GameObject _playerTwo;
    [SerializeField] private float maxDist = 20f;
    [SerializeField] private float startWidth = .2f;
    [SerializeField] private float endWidth = .2f;
    private Color32 RopeColorClose = new ColorHex("#37515F");
    private Color32 RopeColorStretch = new ColorHex("#E85D75");
    


    // Start is called before the first frame update
    void Start()
    {
        _lineRenderer = GetComponent<LineRenderer>();
        _lineRenderer.startWidth = startWidth;
        _lineRenderer.endWidth = endWidth;

    }

    // Update is called once per frame
    void Update()
    {
        
        // Bestemmer hvilke punkter der forbindes
        Vector3 linePosition1 = new Vector3(_playerOne.transform.position.x,
        (float)(_playerOne.transform.position.y),
        _playerOne.transform.position.z);


        Vector3 linePosition2 = new Vector3(_playerTwo.transform.position.x,
            (float)(_playerTwo.transform.position.y),
            _playerTwo.transform.position.z);


        _lineRenderer.SetPosition(0, linePosition1);
        _lineRenderer.SetPosition(1, linePosition2);


        // Bestemmer afstanden mellem de to spillere/linjer
        float newDist = Vector3.Distance(linePosition1, linePosition2);

        // Obtain a number from 0 to 1, based on the current line's length / distance between players
        float lineColorLength = newDist / maxDist;

        // Now set the line's color based on that 0-1 number (0 = blue, 1 = brown)
        Color currentLineColor = Color.Lerp(RopeColorClose, RopeColorStretch, lineColorLength);


        _lineRenderer.startColor = currentLineColor;
        _lineRenderer.endColor = currentLineColor;

    }

}
