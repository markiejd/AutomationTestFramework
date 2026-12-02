using Core; 
using OpenQA.Selenium; 
  
   namespace AppTargets.Forms 
   { 
       public class SwagLabsLoginPage : FormBase 
       { 
           public SwagLabsLoginPage() : base(By.Id("SwagLabsLogin"), "SwagLabsLogin page") 
           { 
               /// Add Elements - Element Idenifiers are LOWER case (apart from ID) 
               /// 
               Elements.Add("ID", By.Id("login-button")); 

               Elements.Add("username",  By.Id("user-name")); 
               Elements.Add("chips", By.XPath("//div[@class='chip-array']")); 
  
           } 
       } 
   } 
