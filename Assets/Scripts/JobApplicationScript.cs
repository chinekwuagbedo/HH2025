using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class JobApplicationGame : MonoBehaviour
{
    // --- Existing Section 1 ---
    [Header("Section 1 - Choose the Correct Sentence")]
    public GameObject section1Panel;
    public Button option1Button;
    public Button option2Button;
    public Button option3Button;
    public int correctOptionIndex = 1; // 0-based: This is the index for the CORRECT choice

    // --- Existing Section 2 ---
    [Header("Section 2 - Cross Out the Bad Line")]
    public GameObject section2Panel;
    public Button[] sentences; // assign 3 buttons in inspector
    private bool badLineCrossed = false;
    private int correctBadLineIndex = 1; // 0-based: NEW - Index of the sentence to cross out

    // --- Section 3: Signature ---
    [Header("Section 3 - Signature")]
    public GameObject section3Panel;
    public Image pen;
    public RectTransform signatureLine;         // Target area for signature
    public LineRenderer signatureLineRenderer; // Make sure Use World Space = false

    private bool penDragging = false;           // Left-click dragging
    private bool isDrawing = false;             // Right-click drawing
    private bool signatureDone = false;
    private List<Vector3> signaturePoints = new List<Vector3>();
    private float minDrawDistance = 5f;        // Minimum distance in pixels to add a new point

    // --- Existing Proceed Button ---
    [Header("Proceed Button")]
    public Button proceedButton;

    private int currentSection = 1;


    void Awake()
    {
        Cursor.visible = true;
    }
    void Start()
    {

        
        // --- Initial setup ---
        if (section1Panel) section1Panel.SetActive(true);
        if (section2Panel) section2Panel.SetActive(false);
        if (section3Panel) section3Panel.SetActive(false);

        if (proceedButton) 
        {
            proceedButton.gameObject.SetActive(true);
            proceedButton.interactable = false;
        }

        // --- Section 1 listeners ---
        if (option1Button) option1Button.onClick.AddListener(() => CheckChoice(0));
        if (option2Button) option2Button.onClick.AddListener(() => CheckChoice(1));
        if (option3Button) option3Button.onClick.AddListener(() => CheckChoice(2));

        // --- Section 2 listeners ---
        if (sentences != null)
        {
            for (int i = 0; i < sentences.Length; i++)
            {
                int idx = i;
                Button btn = sentences[idx];
                if (btn != null)
                {
                    // Pass the index so we know which button was clicked
                    btn.onClick.AddListener(() => CrossOutSentence(idx, btn)); 
                }
                else
                {
                    Debug.LogWarning($"JobApplicationGame: sentences[{idx}] is null in inspector.");
                }
            }
        }
        else
        {
            Debug.LogWarning("JobApplicationGame: 'sentences' array is null (assign 3 buttons).");
        }

        // --- Proceed button listener ---
        if (proceedButton) proceedButton.onClick.AddListener(Proceed);

        // --- Initial LineRenderer setup ---
        if (signatureLineRenderer) signatureLineRenderer.positionCount = 0;
        else Debug.LogError("Signature Line Renderer not assigned!");
    }

    // ----------------- Section 1 (MODIFIED) -----------------
    void CheckChoice(int index)
    {
        // Player can try again until the correct choice is made
        if (index == correctOptionIndex)
        {
            Debug.Log("Correct choice! Proceed available.");
            if (proceedButton) proceedButton.interactable = true;
        }
        else
        {
            Debug.Log("Incorrect. Try again.");
            if (proceedButton) proceedButton.interactable = false; // Ensure it remains disabled
        }
    }

    // ----------------- Section 2 (MODIFIED) -----------------
    void CrossOutSentence(int index, Button s)
    {
        if (s == null) return;
        
        // If the correct line has already been crossed out, do nothing
        if (badLineCrossed)
        {
            Debug.Log("The bad line has already been crossed out.");
            return;
        }

        if (index == correctBadLineIndex)
        {
            // CORRECT CHOICE: Cross it out and enable Proceed
            
            // Apply the strikethrough graphic
            TextMeshProUGUI tmpText = s.GetComponentInChildren<TextMeshProUGUI>(true);
            Text uiText = tmpText == null ? s.GetComponentInChildren<Text>(true) : null;

            if (tmpText != null)
            {
                tmpText.richText = true;
                tmpText.text = "<s>" + tmpText.text + "</s>";
            }
            else if (uiText != null)
            {
                uiText.supportRichText = true;
                uiText.text = "<s>" + uiText.text + "</s>";
            }
            else
            {
                Debug.LogError($"No Text or TextMeshPro component found in '{s.name}'!");
                return;
            }

            // Lock in the correct answer
            badLineCrossed = true;
            s.interactable = false; // Lock this specific button
            
            // Enable Proceed button
            if (proceedButton) 
            {
                proceedButton.interactable = true;
                Debug.Log("Bad line crossed out correctly! Proceed available.");
            }
        }
        else
        {
            // WRONG CHOICE: Do not cross it out, but allow trying again
            Debug.Log("Incorrect line. Try another sentence.");
            // Proceed button remains disabled
            if (proceedButton) proceedButton.interactable = false; 
        }
    }

    // ----------------- Section 3 (UNCHANGED) -----------------
    void Update()
    {
        if (currentSection != 3) return;

        Camera cam = pen.canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : pen.canvas.worldCamera;
        RectTransform canvasRect = pen.canvas.transform as RectTransform;

        Vector2 localMousePos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, Input.mousePosition, cam, out localMousePos);

        // --- Pen Drag (Left Click) ---
        if (Input.GetMouseButtonDown(0) && RectTransformUtility.RectangleContainsScreenPoint(pen.rectTransform, Input.mousePosition, cam))
            penDragging = true;
        if (Input.GetMouseButtonUp(0))
            penDragging = false;

        if (penDragging)
            pen.rectTransform.anchoredPosition = localMousePos;

        // --- Drawing Activation (Right Click) & Proceed Button Activation ---
        if (penDragging)
        {
            if (Input.GetMouseButtonDown(1))
            {
                isDrawing = true;
                
                // Activate Proceed button on first right-click, but ONLY once.
                if (!signatureDone)
                {
                    signatureDone = true;
                    if (proceedButton) proceedButton.interactable = true;
                    Debug.Log("Signature process started. Proceed button active, but you can keep drawing.");
                }
            }
            
            if (Input.GetMouseButtonUp(1))
                isDrawing = false;
            
            // --- Drawing/Line Rendering Logic (ALWAYS ACTIVE when isDrawing is true) ---
            if (isDrawing)
            {
                // Use tip of pen
                Vector3 tipOffset = new Vector3(0, -pen.rectTransform.rect.height / 2f, 0f); // adjust for pen tip
                Vector3 penTipPos = (Vector3)pen.rectTransform.anchoredPosition + tipOffset;

                if (signaturePoints.Count == 0 || Vector3.Distance(signaturePoints[signaturePoints.Count - 1], penTipPos) > minDrawDistance)
                {
                    signaturePoints.Add(penTipPos);
                    signatureLineRenderer.positionCount = signaturePoints.Count;
                    signatureLineRenderer.SetPositions(signaturePoints.ConvertAll(p => (Vector3)p).ToArray());
                }
            }
        }
    }

    // ----------------- Proceed (UNCHANGED) -----------------
    void Proceed()
    {
        if (currentSection == 1)
        {
            if (proceedButton) proceedButton.interactable = false; // Disable for Section 2
            if (section1Panel) section1Panel.SetActive(false);
            if (section2Panel) section2Panel.SetActive(true);
            currentSection = 2;
        }
        else if (currentSection == 2)
        {
            if (proceedButton) proceedButton.interactable = false; // Disable for Section 3
            if (section2Panel) section2Panel.SetActive(false);
            if (section3Panel) section3Panel.SetActive(true);
            currentSection = 3;
        }
        else if (currentSection == 3 && signatureDone)
        {
            Debug.Log("Application complete! Proceed called for the third time. Game ends.");
            // Add your end-game logic here
            
            // Example: Quitting the game/app
            SceneManager.LoadScene("SampleScene");
        }
    }
}