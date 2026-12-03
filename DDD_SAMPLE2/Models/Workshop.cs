namespace DDD2.models
public class Workshop{
 public int id  { get; set; }
 public string title { get; set; }

 public int capacity  { get; set; }
 public string Tostring (){
    return $"{id} + {title} + {capacity}."
 }
 public int compareto(workshop? other){
    return this.compareto(other); 
 }
}