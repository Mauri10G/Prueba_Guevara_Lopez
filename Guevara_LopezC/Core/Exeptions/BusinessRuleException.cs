namespace Guevara_LopezC.Core.Exeptions;

[Serializable]
internal class BusinessRuleException : Exception
{
    public BusinessRuleException(string message): base(message)
    {
    }
}