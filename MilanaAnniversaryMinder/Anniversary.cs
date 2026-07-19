/*
 * File Name: Anniversary.cs
 * Description: Data models representing a single anniversary record and its mailing address.
 * Date Created: 2026-07-06
 * Author: Milana Meftakhutdinova (ID: 1198436)
 */

namespace MilanaAnniversaryMinder
{
    internal class Anniversary
    {
        public string Celebrants { get; set; } = "";
        public string AnniversaryDate { get; set; } = "";
        public string AnniversaryType { get; set; } = "";
        public string Description { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public Address Address { get; set; } = new Address();
    }

    internal class Address
    {
        public string StreetAddress { get; set; } = "";
        public string Municipality { get; set; } = "";
        public string Province { get; set; } = "";
        public string PostalCode { get; set; } = "";
    }
}
