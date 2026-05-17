Imports System.Security.Cryptography
Imports System.Text

Module ModuloSistema
    'Todo elementos definidos como Public
    ' se puede usar en todas las soluciones

    Public cCadenaBdGym As String = "Data Source=DESKTOP-UEADBQ4\SQLEXPRESS;Initial Catalog=BDGym;Integrated Security=True;TrustServerCertificate=True"

    'variable para recuperar cliente
    Public vClienteRecuperado As Integer = 0

    'variable para recuperar usuario
    Public vUsuarioRecuperado As Integer = 0

    ' Variable para recuperar Dato Fisico del cliente
    Public vDatoFisicoRecuperado As Integer = 0

    ' Variable para recuperar Lesion
    Public vLesionRecuperada As Integer = 0

    ' Variable para recuperar tipo objetivo
    Public vTipoObjetivoRecuperado As Integer = 0

    ' Variable para recuperar objetivo
    Public vObjetivoRecuperado As Integer = 0

    ' Variable para recuperar progreso
    Public vProgresoRecuperado As Integer = 0

    ' Variable para recuperar Historial rutina
    Public vHistorialRutinaRecuperado As Integer = 0

    ' Variable para recuperar planes
    Public vPlanesRecuperado As Integer = 0

    ' Variable para recuperar membresia
    Public vMembresiaRecuperado As Integer = 0

    ' Variable para recuperar contrato
    Public vContratoRecuperado As Integer = 0

    ' Variable para recuperar contrato plan
    Public vContratoPlanRecuperado As Integer = 0

    ' Variable para recuperar metodo pago
    Public vMetodoPagoRecuperado As Integer = 0

    ' Variable para recuperar pago contrato plan
    Public vPagoContratoPlanRecuperado As Integer = 0

    ' Variable para recuperar pago contrato membresia
    Public vPagoContratoMembresiaRecuperado As Integer = 0

    ' Variable para recuperar rol
    Public vRolRecuperado As Integer = 0

    ' Variable para recuperar empleado
    Public vEmpleadoRecuperado As Integer = 0

    ' Variable para recuperar contrato membresia
    Public vContratoMembresiaRecuperado As Integer = 0

    '========== FUNCIONES DE ENCRIPTACIÓN MD5 ==========

    'Función principal para obtener el hash MD5 de cualquier texto
    Public Function ObtenerDatoEncriptado(ByVal DatoAEncriptar As MD5, ByVal Ingreso As String) As String
        ' Convierte el texto a Array de Bits
        Dim data As Byte() = DatoAEncriptar.ComputeHash(Encoding.UTF8.GetBytes(Ingreso))
        ' Crea Stringbuilder para colección de bytes y crea un string.
        Dim sBuilder As New StringBuilder()
        'Recorrer la cadena a encriptar y lo convierte a Hexadecimal
        Dim i As Integer
        For i = 0 To data.Length - 1
            sBuilder.Append(data(i).ToString("x2"))
        Next i
        ' Retorna el dato en hexadecimal.
        Return sBuilder.ToString()
    End Function

    'Función simplificada para encriptar cualquier dato desde cualquier formulario
    Public Function EncriptarTexto(ByVal textoAEncriptar As String) As String
        Try
            Using md5Hash As MD5 = MD5.Create()
                Dim textoEncriptado As String = ObtenerDatoEncriptado(md5Hash, textoAEncriptar)
                Return textoEncriptado
            End Using
        Catch ex As Exception
            ' En caso de error, retorna cadena vacía o podrías lanzar la excepción
            Return ""
        End Try
    End Function

    'Función para validar si un texto coincide con un hash MD5 (útil para login)
    Public Function ValidarTextoEncriptado(ByVal textoOriginal As String, ByVal hashMD5 As String) As Boolean
        Try
            Dim hashDelTexto As String = EncriptarTexto(textoOriginal)
            Return hashDelTexto.Equals(hashMD5, StringComparison.OrdinalIgnoreCase)
        Catch ex As Exception
            Return False
        End Try
    End Function




End Module
