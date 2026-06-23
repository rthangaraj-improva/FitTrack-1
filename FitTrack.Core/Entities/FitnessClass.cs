
namespace FitTrack.Core.Entities;


public class FitnessClass{

    public int Id {get;set;}

    public string Name {get;set;}=string.Empty;

    public string IntructorName {get;set;}=string.Empty;

    public DateTime StartTime {get;set;}

    public int Capacity {get;set;}
    
}