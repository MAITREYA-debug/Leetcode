public class Solution {
    public bool ContainsDuplicate(int[] nums) {

        HashSet<int> numbers = new HashSet<int>();

        
        foreach(int num in nums){
          if(!numbers.Add(num)){
            return true;
          }
           
        }

        return false;

       
        
    }
}