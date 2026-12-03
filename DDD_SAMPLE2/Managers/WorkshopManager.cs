namespace DDD2.WorkshopManager; 
public class WorkshopManager : Imanager 

{
 list<workshop> workshops; 
 //constructor 
 public WorkshopManager()
 {
    workshops= new list<workshop>(); 
 }   
  }
  public void additem(Workshop Workshop){
      workshops.add(workshop); 
  }
    //read
    public workshop getbyid(int id){
        return workshops.where( workshops => workshop.id= id).firstordefault(); 
    } 

   public list<workshop> getall(){
        return workshops; 
    }
 
    public void updateitem(int id, workshop workshop){
        var workshop= workshops.where(w => w.id.equals(id)).firstordefault(); 
         
    }
    public workshop deltebyid (int id){
        var workshop= getbyid(id);
        //null check will be done here 
        workshops.remove(workshop); 
        return workshop; 
    } 
    public list<workshop> delteall(){
        var result=workshops; 
        workshops=new list<workshop>; 
        return result; 
    } 

}