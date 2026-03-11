
// Detta interface används för objekt som behöver få en referens
// till LevelManager skickad till sig.


public interface ILevelInjectable
{
   
    // Den här metoden används för att skicka in LevelManager
  void InjectLevelManager(LevelManager levelManager);
}