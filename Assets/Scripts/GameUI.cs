using UnityEngine;
using UnityEngine.UIElements;

public class GameUI : MonoBehaviour
{
   private Label scoreLabel;
   private Label livesLabel;

   void OnEnable()
   {

    UIDocument uiDocument = GetComponent<UIDocument>();
    scoreLabel = uiDocument.rootVisualElement.Q<Label>("ScoreLabel");
    livesLabel = uiDocument.rootVisualElement.Q<Label>("LivesLabel");

   }
   void Update()
   {
    if (GameController.Instance != null)
    {
        scoreLabel.text = "Score: " + GameController.Instance.Score;
        livesLabel.text ="Lives: " + GameController.Instance.Lives; 
    }
    
   
   }
}
