Imports System.ComponentModel
Imports System.Reflection
Imports System.Text.RegularExpressions
Imports System.Web.UI
Imports System.Web.UI.HtmlControls
Imports System.Web.UI.WebControls
Imports Microsoft.VisualBasic
Imports System.IO
Imports System.Net.Mail
Imports System.Net.Mail.MailAddress


Public NotInheritable Class Validation
    Private Sub New()
    End Sub
    '<System.Runtime.CompilerServices.Extension()> _
    Public Shared Sub DisplayError(ByVal source As System.Web.UI.ITextControl, ByVal message As String)
        Dim ctrl = TryCast(source, System.Web.UI.WebControls.WebControl)
        If ctrl Is Nothing Then
            Return
        End If

        ctrl.Attributes("invalid") = message
        ctrl.Attributes("invalidVal") = source.Text
        ctrl.Page.ClientScript.RegisterStartupScript(ctrl.Page.[GetType](), "error_" & ctrl.ID, "$('#" & ctrl.ClientID & "').highlight();", True)

        'display message at top in case missed at control
        Util.DisplayMessage(message)
    End Sub

    ''' <summary>
    ''' To perform server validation (as a backup to client side validation) call this method on postback in the MasterPage Page_Load method.
    ''' </summary>
    Public Shared Sub PerformValidation(ByVal Page As System.Web.UI.Page)
        'get postback control
        Dim ctrl As Control = Nothing

        If Not [String].IsNullOrEmpty(Page.Request.Params("__EVENTTARGET")) Then
            ctrl = Page.FindControl(Page.Request.Params("__EVENTTARGET"))
        End If

        Dim i As Integer = 0
        While ctrl Is Nothing AndAlso i < Page.Request.Form.Count
            If [String].IsNullOrEmpty(Page.Request.Form.Keys(i)) Then
                Continue While
            End If

            Dim id As String = Page.Request.Form.Keys(i)

            ' handle ImageButton controls ...
            If id.EndsWith(".x") OrElse id.EndsWith(".y") Then
                id = id.Substring(0, id.Length - 2)
            End If

            Dim c As System.Web.UI.Control = Page.FindControl(id)
            If TypeOf c Is System.Web.UI.WebControls.Button OrElse TypeOf c Is System.Web.UI.WebControls.ImageButton Then
                ctrl = c
            End If
            i += 1
        End While

        'if postback ctrl not a button skip valiator checks
        If TryCast(ctrl, IButtonControl) Is Nothing Then
            Return
        End If

        'retrive validation group if exists otherwise return
        Dim validationGroup As String = ctrl.[GetType]().GetProperty("OnClientClick").GetValue(ctrl, Nothing).ToString()
        Dim match As Match = Regex.Match(validationGroup, "validate\('(.*?)'\)")
        If match.Groups.Count < 2 OrElse match.Groups(1).Value = "" Then
            Return
        End If
        validationGroup = match.Groups(1).Value

        Dim isvalid As Boolean = True
        Dim k As String
        'validate all controls p
        'For Each id As String In Page.Request.Form.AllKeys.Where(Function(k) Not [String].IsNullOrEmpty(k))
        For Each id As String In Page.Request.Form.AllKeys(k >= [String].IsNullOrEmpty(k))
            Dim field As Control = Page.FindControl(id)
            Dim attr As System.Web.UI.AttributeCollection = Nothing
            Dim disabled As Boolean = True
            Dim value As String = Page.Request.Form(id)

            If TypeOf field Is WebControl Then
                attr = TryCast(field, WebControl).Attributes
                disabled = Not TryCast(field, WebControl).Enabled
            ElseIf TypeOf field Is HtmlControl Then
                attr = TryCast(field, HtmlControl).Attributes
                disabled = TryCast(field, HtmlControl).Disabled
            End If

            'do not validate if param is not a control, or control is disabled, or validationgroup is different
            If disabled OrElse Not validationGroup.Equals(attr("validate"), StringComparison.CurrentCultureIgnoreCase) Then
                Continue For
            End If

            Dim type As String = Nothing

            If [String].IsNullOrEmpty(value) Then
                If Not [String].IsNullOrEmpty(attr("require")) Then
                    type = "require"
                End If
            Else
                If Not [String].IsNullOrEmpty(attr("regular")) AndAlso Not [String].IsNullOrEmpty(attr("validExpress")) AndAlso Not Regex.IsMatch(value, attr("validExpress")) Then
                    type = "regular"
                End If

                If Not [String].IsNullOrEmpty(attr("regular")) AndAlso Not [String].IsNullOrEmpty(attr("invalidExpress")) AndAlso Regex.IsMatch(value, attr("invalidExpress")) Then
                    type = "regular"
                End If

                If Not [String].IsNullOrEmpty(attr("compare")) AndAlso Not [String].IsNullOrEmpty(attr("compareTo")) AndAlso value <> Page.Request.Form(attr("compareTo").Replace("_"c, "$"c)) Then
                    type = "compare"
                End If

                If Not [String].IsNullOrEmpty(attr("invalid")) AndAlso Not [String].IsNullOrEmpty(attr("invalidVal")) AndAlso value = attr("invalidVal") Then
                    type = "invalid"
                End If

                If Not [String].IsNullOrEmpty(attr("email")) Then
                    Try

                        'System.Net.Mail.MailAddress(value)
                    Catch generatedExceptionName As FormatException
                        type = "email"
                    End Try
                End If
            End If

            If type IsNot Nothing Then
                isvalid = False
                If TypeOf ctrl Is ITextControl Then
                    TryCast(ctrl, ITextControl).Text.ToString(attr(type))
                Else
                    Util.DisplayMessage(attr(type))
                End If
            End If
        Next

        'if failed validation, cancel click or command event by removing the event handler
        If Not isvalid Then
            Dim click As EventInfo = ctrl.[GetType]().GetEvent("Click")
            Dim command As EventInfo = ctrl.[GetType]().GetEvent("Command")

            Dim flags As BindingFlags = BindingFlags.Instance Or BindingFlags.NonPublic
            Dim eh As EventHandlerList = DirectCast(ctrl.[GetType]().GetProperty("Events", flags).GetValue(ctrl, Nothing), EventHandlerList)
            Dim entry As Object = eh.[GetType]().GetField("head", flags).GetValue(eh)

            While entry IsNot Nothing
                Dim handler As [Delegate] = DirectCast(entry.[GetType]().GetField("handler", flags).GetValue(entry), [Delegate])
                Try
                    click.RemoveEventHandler(ctrl, handler)
                Catch generatedExceptionName As Exception
                End Try
                Try
                    command.RemoveEventHandler(ctrl, handler)
                Catch generatedExceptionName As Exception
                End Try
                entry = entry.[GetType]().GetField("next", flags).GetValue(entry)
            End While
        End If
    End Sub
End Class

