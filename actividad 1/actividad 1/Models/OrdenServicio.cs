using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace actividad_1.Models
{
    /// <summary>
    /// Representa una orden de servicio del taller TechFix Bolivia.
    /// Las validaciones se declaran con DataAnnotations y se muestran en español.
    /// </summary>
    public class OrdenServicio
    {
        [Display(Name = "N.º interno")]
        public int Id { get; set; }

        [Display(Name = "Código de orden")]
        [StringLength(20, ErrorMessage = "El código de orden no puede superar los 20 caracteres.")]
        public string CodigoOrden { get; set; } = string.Empty;

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres.")]
        [Display(Name = "Nombre del cliente")]
        public string NombreCliente { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono de contacto es obligatorio.")]
        [Phone(ErrorMessage = "Ingresa un teléfono válido, por ejemplo 712-34567.")]
        [StringLength(20, ErrorMessage = "El teléfono no puede superar los 20 caracteres.")]
        [Display(Name = "Teléfono de contacto")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "Indica el tipo de equipo que ingresa al taller.")]
        [StringLength(40, ErrorMessage = "El tipo de equipo no puede superar los 40 caracteres.")]
        [Display(Name = "Equipo")]
        public string Equipo { get; set; } = string.Empty;

        [Required(ErrorMessage = "La marca y el modelo son obligatorios.")]
        [StringLength(80, ErrorMessage = "La marca y modelo no pueden superar los 80 caracteres.")]
        [Display(Name = "Marca y modelo")]
        public string MarcaModelo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Describe el problema reportado por el cliente.")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "El problema debe describirse entre 10 y 500 caracteres.")]
        [Display(Name = "Problema reportado")]
        public string ProblemaReportado { get; set; } = string.Empty;

        [Required(ErrorMessage = "Selecciona el estado de la orden.")]
        [RegularExpression(@"^(Recibido|En Diagnóstico|Reparado|Entregado)$",
            ErrorMessage = "Selecciona un estado válido para la orden.")]
        [Display(Name = "Estado")]
        public string Estado { get; set; } = "Recibido";

        [Range(typeof(decimal), "0", "9999999",
            ErrorMessage = "El costo estimado debe estar entre Bs 0 y Bs 9.999.999.")]
        [Display(Name = "Costo estimado (Bs)")]
        public decimal CostoEstimado { get; set; }

        [Display(Name = "Fecha de ingreso")]
        [DataType(DataType.Date)]
        public DateTime FechaIngreso { get; set; } = DateTime.Today;

        /// <summary>Estados permitidos para una orden (fuente única para formularios y filtros).</summary>
        public static readonly string[] EstadosDisponibles =
        {
            "Recibido",
            "En Diagnóstico",
            "Reparado",
            "Entregado"
        };

        /// <summary>Clase CSS del badge según el estado, usada por las vistas.</summary>
        public string ClaseEstado => Estado switch
        {
            "Recibido" => "tf-badge-recibido",
            "En Diagnóstico" => "tf-badge-diagnostico",
            "Reparado" => "tf-badge-reparado",
            "Entregado" => "tf-badge-entregado",
            _ => "tf-badge-recibido"
        };

        /// <summary>Costo formateado para mostrar en pantalla (moneda boliviana).</summary>
        public string CostoFormateado =>
            "Bs " + CostoEstimado.ToString("N2", CultureInfo.InvariantCulture);
    }
}
