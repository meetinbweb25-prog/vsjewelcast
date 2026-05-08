Imports System.Web
Imports System.Web.Services
Imports System.Web.Services.Protocols

<WebService(Namespace:="http://tempuri.org/")> _
<WebServiceBinding(ConformsTo:=WsiProfiles.BasicProfile1_1)> _
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Public Class Autocomplete
     Inherits System.Web.Services.WebService

    <WebMethod()> _
    Public Function HelloWorld() As String
        Return "Hello World"
    End Function

    <WebMethod()> _
        Public Function GetSuggestions(ByVal prefixText As String, ByVal count As Integer) As String()

        Dim responses As ArrayList = New ArrayList
        For i As Integer = 0 To count - 1
            responses.Add(prefixText & ChrW(i + 65))
        Next
        Return responses.ToArray()

    End Function

End Class

