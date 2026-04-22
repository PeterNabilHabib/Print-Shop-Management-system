using Natee.Models;

namespace Natee.Services
{
 public static class Session
 {
 // Holds the currently authenticated user for the running application
 public static User? CurrentUser { get; set; }

 public static bool IsAuthenticated => CurrentUser != null;

 public static void Clear()
 {
 CurrentUser = null;
 }
 }
}
