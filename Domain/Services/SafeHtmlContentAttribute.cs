using System.ComponentModel.DataAnnotations;
using Ganss.Xss;

namespace Spark.Domain.Services; 

[AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
public class SafeHtmlContentAttribute : ValidationAttribute
{
    protected override ValidationResult IsValid(object value, ValidationContext validationContext)
    {
        if (value is string content)
        {
            var sanitizer = new HtmlSanitizer();

            sanitizer.AllowedAttributes.Add("class");
            sanitizer.AllowedTags.Add("img");
            // Explicitly remove <script> tag
            sanitizer.AllowedAttributes.Remove("script");
            

            // Remove attributes related to JavaScript and jQuery
            string[] disallowedAttributes = {
                "onclick", "ondblclick", "onmousedown", "onmousemove", "onmouseover",
                "onmouseout", "onmouseup", "onkeydown", "onkeypress", "onkeyup",
                "onabort", "onerror", "onload", "onresize", "onscroll", "onunload",
                "onselect", "onchange", "onsubmit", "onreset", "onfocus", "onblur",
                "onreadystatechange", "oncontextmenu", "download", "formaction",
                "onformchange", "onforminput", "oninput", "oninvalid", "postmessage",
                "onmessage", "onoffline", "ononline", "onpopstate", "onshow",
                "onstorage", "ontoggle", "onwheel", "ping", "oncanplay",
                "oncanplaythrough", "oncuechange", "ondrag", "ondragend",
                "ondragenter", "ondragleave", "ondragover", "ondragstart", "ondrop",
                "ondurationchange", "onemptied", "onended", "onerror", "onloadeddata",
                "onloadedmetadata", "onloadstart", "onpause", "onplay",
                "onplaying", "onprogress", "onratechange", "onseeked",
                "onseeking", "onstalled", "onsuspend", "ontimeupdate", "onvolumechange",
                "onwaiting"
            };

            foreach (var attribute in disallowedAttributes)
            {
                sanitizer.AllowDataAttributes = false; // To prevent data-* attributes which can be used for JavaScript bindings
                sanitizer.AllowedAttributes.Remove(attribute);
            }

            var sanitizedContent = sanitizer.Sanitize(content);
            // Override the property value with the sanitized version
            var property = validationContext.ObjectType.GetProperty(validationContext.MemberName);
            property.SetValue(validationContext.ObjectInstance, sanitizedContent);
           
        }

        return ValidationResult.Success;
    }
}