using DDD2.models; 
public interface Imanager{
    //update
    void additem(Workshop Workshop); 
    //read
    workshopt getbyid(int id); 

    list<workshop> getall(); 
 
    void updateitem(int id, workshop workshop); 
    workshop deltebyid (int id); 
    list<workshop> delteall(); 
}