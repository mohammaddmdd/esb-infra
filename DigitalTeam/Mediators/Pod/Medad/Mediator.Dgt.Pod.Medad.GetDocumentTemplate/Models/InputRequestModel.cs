namespace Mediator.Dgt.Pod.Medad.GetDocumentTemplate.Models
{
    public class InputRequest
    {
        /// <summary>
        /// صفحه بندی
        /// </summary>
        public int? Offset { get; set; }

        /// <summary>
        /// تعداد آبجکت مورد انتظار در هر صفحه
        /// </summary>
        public int? Size { get; set; }

        /// <summary>
        /// شناسه دسته بندی
        /// </summary>
        public int? ParentId { get; set; }
    }
}