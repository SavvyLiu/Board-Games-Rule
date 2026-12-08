namespace Board_Games_Rule.Models;
public record GameUi(int Id,string Name,string Description,string RulebookUrl,string CoverClass);
public record QuestionUi(int Id,int GameId,string Header,string Body,string Username,int UpvoteCount,int AnswerCount,bool HasOfficialAnswer);
public record AnswerUi(int Id,int QuestionId,string Text,int UpvoteCount,string Username,bool IsOfficial,string? RulebookCitationUrl);
public class GamePageVm { public GameUi Game {get;set;}=new(3,"UNO","Match cards by colour or number.","https://service.mattel.com/instruction_sheets/42001pr.pdf","cover-uno"); public IEnumerable<QuestionUi> Questions {get;set;}=Array.Empty<QuestionUi>(); }
public class QuestionPageVm {public QuestionUi Question {get;set;}=new(0,3,"","","",0,0,false);public IEnumerable<AnswerUi> Answers {get;set;}=Array.Empty<AnswerUi>();public string? RulebookUrl {get;set;} }
public class AskQuestionVm { public int GameId {get;set;}=3; public string GameName {get;set;}="UNO"; public string Header {get;set;}=""; public string Body {get;set;}=""; public string Username {get;set;}=""; }
