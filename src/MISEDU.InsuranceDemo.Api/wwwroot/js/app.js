/**
 * MIS.EDU – Phân hệ Quản lý Nhân sự (HRM) | Hồ sơ Bảo hiểm BHXH & BHYT
 * UI/UX Pro Max Flagship Edition (ES6 Vanilla JS, UTF-8 BOM Excel Export, 360° Timeline, WCAG 2.2)
 */
(() => {
    "use strict";

    const BASE_REFERENCE_SALARY_VND = 2340000;
    const DONUT_CIRCUMFERENCE = 2 * Math.PI * 46;

    const API = {
        dashboard: "/v1/hrm/Dashboard/Summary",
        bhxh: "/v1/hrm/HrEmployeeSocialInsurance",
        bhyt: "/v1/hrm/HrEmployeeHealthInsurance",
        employees: "/v1/hrm/HrEmployees",
        catalogs: {
            academicRank: {
                endpoint: "/v1/hrm/HrAcademicRank",
                label: "Học hàm",
                tableTitle: "Danh mục Học hàm"
            },
            scientificTitle: {
                endpoint: "/v1/hrm/HrScientificTitle",
                label: "Chức danh khoa học",
                tableTitle: "Danh mục Chức danh khoa học"
            },
            salaryBenefitMethod: {
                endpoint: "/v1/hrm/HrSalaryBenefitMethod",
                label: "Hình thức hưởng lương",
                tableTitle: "Danh mục Hình thức hưởng lương"
            }
        }
    };

    const BREADCRUMB_LABELS = {
        "tab-dashboard": "Tổng quan Bảo hiểm",
        "tab-bhxh": "Quá trình Bảo hiểm Xã hội (BHXH)",
        "tab-bhyt": "Quá trình Bảo hiểm Y tế (BHYT)",
        "tab-hrm": "Hồ sơ Cán bộ & Danh mục Hệ thống"
    };

    const FIELD_ID_MAP = {
        ins: {
            employeeId: "ins-employee-id",
            fromMonth: "ins-from-month",
            toMonth: "ins-to-month",
            unitName: "ins-unit-name",
            salaryValue: "ins-salary-value",
            salaryValueType: "ins-salary-type",
            allowanceValue: "ins-allowance-value",
            allowanceValueType: "ins-allowance-type",
            proofFileName: "ins-proof-file",
            proofFileBase64: "ins-proof-file"
        },
        emp: {
            employeeCode: "emp-code",
            fullName: "emp-fullname",
            gender: "emp-gender",
            dateOfBirth: "emp-dob",
            email: "emp-email",
            phoneNumber: "emp-phone",
            departmentName: "emp-department",
            positionName: "emp-position",
            academicRankId: "emp-academic-rank",
            scientificTitleId: "emp-scientific-title",
            salaryBenefitMethodId: "emp-benefit-method"
        },
        cat: {
            code: "cat-code",
            name: "cat-name",
            description: "cat-description"
        }
    };

    const SVG_ICONS = {
        eye: `<svg class="icon icon-xs" viewBox="0 0 24 24" aria-hidden="true"><path d="M2 12s3.5-7 10-7 10 7 10 7-3.5 7-10 7-10-7-10-7Z"></path><circle cx="12" cy="12" r="3"></circle></svg>`,
        edit: `<svg class="icon icon-xs" viewBox="0 0 24 24" aria-hidden="true"><path d="M12 20h9"></path><path d="M16.5 3.5a2.12 2.12 0 0 1 3 3L7 19l-4 1 1-4Z"></path></svg>`,
        trash: `<svg class="icon icon-xs" viewBox="0 0 24 24" aria-hidden="true"><path d="M3 6h18"></path><path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"></path><path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"></path></svg>`,
        clock: `<svg class="icon icon-xs" viewBox="0 0 24 24" aria-hidden="true"><circle cx="12" cy="12" r="10"></circle><polyline points="12 6 12 12 16 14"></polyline></svg>`
    };

    const state = {
        currentTabId: "tab-dashboard",
        activeEmployees: [],
        allEmployeesList: [],
        bhxhList: [],
        bhytList: [],
        tableView: {
            BHXH: { sortField: "fromMonth", sortDir: "desc", page: 1, pageSize: 10 },
            BHYT: { sortField: "fromMonth", sortDir: "desc", page: 1, pageSize: 10 }
        },
        currentCatalogKey: "academicRank",
        catalogItems: [],
        activeCatalogOptions: {
            academicRank: [],
            scientificTitle: [],
            salaryBenefitMethod: []
        },
        selectedProofFile: null,
        existingProofInfo: null,
        pendingDeleteAction: null,
        lastFocusedElement: null
    };

    // ==================== UTILITIES ====================
    function escapeHtml(value) {
        if (value === null || value === undefined) return "";
        return String(value)
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&#39;");
    }

    function getInitials(fullName) {
        if (!fullName) return "CB";
        const parts = String(fullName).trim().split(/\s+/).filter(Boolean);
        if (parts.length === 0) return "CB";
        if (parts.length === 1) return parts[0].substring(0, 2).toUpperCase();
        return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase();
    }

    function formatVnd(amount) {
        const num = Number(amount || 0);
        return new Intl.NumberFormat("vi-VN").format(Math.round(num)) + " ₫";
    }

    function formatNumberVi(val) {
        if (val === null || val === undefined) return "0";
        return new Intl.NumberFormat("vi-VN", { maximumFractionDigits: 4 }).format(Number(val));
    }

    function formatPctVi(pct) {
        return new Intl.NumberFormat("vi-VN", { minimumFractionDigits: 1, maximumFractionDigits: 1 }).format(pct) + "%";
    }

    function formatDateVi(isoStr) {
        if (!isoStr) return "—";
        const d = new Date(isoStr);
        if (Number.isNaN(d.getTime())) return "—";
        const dd = String(d.getDate()).padStart(2, "0");
        const mm = String(d.getMonth() + 1).padStart(2, "0");
        const yyyy = d.getFullYear();
        return `${dd}/${mm}/${yyyy}`;
    }

    function formatMonthVi(isoStr) {
        if (!isoStr) return "Hiện tại";
        const d = new Date(isoStr);
        if (Number.isNaN(d.getTime())) return "Hiện tại";
        const mm = String(d.getMonth() + 1).padStart(2, "0");
        return `${mm}/${d.getFullYear()}`;
    }

    function formatDateTimeVi(isoStr) {
        if (!isoStr) return "—";
        const d = new Date(isoStr);
        if (Number.isNaN(d.getTime())) return "—";
        const dd = String(d.getDate()).padStart(2, "0");
        const mm = String(d.getMonth() + 1).padStart(2, "0");
        const yyyy = d.getFullYear();
        const hh = String(d.getHours()).padStart(2, "0");
        const mi = String(d.getMinutes()).padStart(2, "0");
        return `${dd}/${mm}/${yyyy} ${hh}:${mi}`;
    }

    function getTimestampFileSlug() {
        const now = new Date();
        const yyyy = now.getFullYear();
        const mm = String(now.getMonth() + 1).padStart(2, "0");
        const dd = String(now.getDate()).padStart(2, "0");
        const hh = String(now.getHours()).padStart(2, "0");
        const mi = String(now.getMinutes()).padStart(2, "0");
        return `${yyyy}${mm}${dd}_${hh}${mi}`;
    }

    function toMonthInputValue(isoStr) {
        if (!isoStr) return "";
        const d = new Date(isoStr);
        if (Number.isNaN(d.getTime())) return "";
        const yyyy = d.getFullYear();
        const mm = String(d.getMonth() + 1).padStart(2, "0");
        return `${yyyy}-${mm}`;
    }

    function toDateInputValue(isoStr) {
        if (!isoStr) return "";
        const d = new Date(isoStr);
        if (Number.isNaN(d.getTime())) return "";
        const yyyy = d.getFullYear();
        const mm = String(d.getMonth() + 1).padStart(2, "0");
        const dd = String(d.getDate()).padStart(2, "0");
        return `${yyyy}-${mm}-${dd}`;
    }

    function statusBadgeHtml(isActived) {
        if (Number(isActived) === 1) {
            return `<span class="badge badge-active"><span class="badge-dot" aria-hidden="true"></span>Đang sử dụng</span>`;
        }
        return `<span class="badge badge-deleted"><span class="badge-dot" aria-hidden="true"></span>Đã xóa</span>`;
    }

    function renderSkeletonRows(colCount, rowCount = 4) {
        return Array.from({ length: rowCount }, () =>
            `<tr>${Array.from({ length: colCount }, () => `<td><div class="skeleton-bar"></div></td>`).join("")}</tr>`
        ).join("");
    }

    function debounce(fn, delayMs = 240) {
        let timerId = null;
        return (...args) => {
            if (timerId) clearTimeout(timerId);
            timerId = setTimeout(() => fn(...args), delayMs);
        };
    }

    function showToast(message, isError = false) {
        const container = document.getElementById("toast-container");
        if (!container) return;

        const toast = document.createElement("div");
        toast.className = `toast ${isError ? "toast-error" : ""}`;
        toast.setAttribute("role", isError ? "alert" : "status");
        toast.textContent = message;
        container.appendChild(toast);

        setTimeout(() => {
            toast.style.opacity = "0";
            toast.style.transition = "opacity 0.22s ease";
            setTimeout(() => toast.remove(), 240);
        }, 3500);
    }

    // ==================== NATIVE OPENXML MICROSOFT EXCEL (.XLSX) WORKBOOK ENGINE ====================
    // Generates 100% spec-compliant Office Open XML (.xlsx) workbooks natively in pure Vanilla JS (offline, 0 CDN)
    // with official MIS.EDU formatting, column widths, merged headers, zebra borders, status badges & live SUM/ROUND formulas.

    const CRC32_TABLE = (() => {
        const tbl = new Uint32Array(256);
        for (let i = 0; i < 256; i++) {
            let c = i;
            for (let k = 0; k < 8; k++) {
                c = (c & 1) ? (0xEDB88320 ^ (c >>> 1)) : (c >>> 1);
            }
            tbl[i] = c >>> 0;
        }
        return tbl;
    })();

    function computeCrc32(bytes) {
        let crc = 0xFFFFFFFF;
        for (let i = 0; i < bytes.length; i++) {
            crc = CRC32_TABLE[(crc ^ bytes[i]) & 0xFF] ^ (crc >>> 8);
        }
        return (crc ^ 0xFFFFFFFF) >>> 0;
    }

    function escapeXml(val) {
        return String(val ?? "")
            .replace(/&/g, "&amp;")
            .replace(/</g, "&lt;")
            .replace(/>/g, "&gt;")
            .replace(/"/g, "&quot;")
            .replace(/'/g, "&apos;");
    }

    function xlsxColName(col1Based) {
        let n = col1Based;
        let s = "";
        while (n > 0) {
            const rem = (n - 1) % 26;
            s = String.fromCharCode(65 + rem) + s;
            n = Math.floor((n - 1) / 26);
        }
        return s;
    }

    function buildZipStoreBlob(entries) {
        const encoder = new TextEncoder();
        const now = new Date();
        const dosTime = ((now.getHours() & 0x1F) << 11) | ((now.getMinutes() & 0x3F) << 5) | ((now.getSeconds() >> 1) & 0x1F);
        const dosDate = (((Math.max(1980, now.getFullYear()) - 1980) & 0x7F) << 9) | (((now.getMonth() + 1) & 0x0F) << 5) | (now.getDate() & 0x1F);

        const localChunks = [];
        const centralChunks = [];
        let localOffset = 0;

        entries.forEach(entry => {
            const nameBytes = encoder.encode(entry.path);
            const dataBytes = typeof entry.content === "string" ? encoder.encode(entry.content) : entry.content;
            const crc = computeCrc32(dataBytes);
            const size = dataBytes.length;

            const localHeader = new Uint8Array(30 + nameBytes.length);
            const lv = new DataView(localHeader.buffer);
            lv.setUint32(0, 0x04034b50, true);
            lv.setUint16(4, 20, true);
            lv.setUint16(6, 0x0800, true);
            lv.setUint16(8, 0, true);
            lv.setUint16(10, dosTime, true);
            lv.setUint16(12, dosDate, true);
            lv.setUint32(14, crc, true);
            lv.setUint32(18, size, true);
            lv.setUint32(22, size, true);
            lv.setUint16(26, nameBytes.length, true);
            lv.setUint16(28, 0, true);
            localHeader.set(nameBytes, 30);

            localChunks.push(localHeader, dataBytes);

            const centralHeader = new Uint8Array(46 + nameBytes.length);
            const cv = new DataView(centralHeader.buffer);
            cv.setUint32(0, 0x02014b50, true);
            cv.setUint16(4, 20, true);
            cv.setUint16(6, 20, true);
            cv.setUint16(8, 0x0800, true);
            cv.setUint16(10, 0, true);
            cv.setUint16(12, dosTime, true);
            cv.setUint16(14, dosDate, true);
            cv.setUint32(16, crc, true);
            cv.setUint32(20, size, true);
            cv.setUint32(24, size, true);
            cv.setUint16(28, nameBytes.length, true);
            cv.setUint16(30, 0, true);
            cv.setUint16(32, 0, true);
            cv.setUint16(34, 0, true);
            cv.setUint16(36, 0, true);
            cv.setUint32(38, 0, true);
            cv.setUint32(42, localOffset, true);
            centralHeader.set(nameBytes, 46);

            centralChunks.push(centralHeader);
            localOffset += localHeader.length + size;
        });

        let centralSize = 0;
        centralChunks.forEach(c => { centralSize += c.length; });

        const eocd = new Uint8Array(22);
        const ev = new DataView(eocd.buffer);
        ev.setUint32(0, 0x06054b50, true);
        ev.setUint16(4, 0, true);
        ev.setUint16(6, 0, true);
        ev.setUint16(8, entries.length, true);
        ev.setUint16(10, entries.length, true);
        ev.setUint32(12, centralSize, true);
        ev.setUint32(16, localOffset, true);
        ev.setUint16(20, 0, true);

        return new Blob([...localChunks, ...centralChunks, eocd], {
            type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"
        });
    }

    function createMiseduXlsxStyleRegistry() {
        const xfDefs = [
            // 0: Default Normal
            { numFmtId: 0, fontId: 0, fillId: 0, borderId: 0, h: "left", v: "center", wrap: 0 },
            // 1: Org Header Top (MIS.EDU)
            { key: "ORG_TOP", numFmtId: 0, fontId: 1, fillId: 0, borderId: 0, h: "center", v: "center", wrap: 0 },
            // 2: Org Header Sub (PHÒNG TỔ CHỨC - HÀNH CHÍNH)
            { key: "ORG_SUB", numFmtId: 0, fontId: 2, fillId: 0, borderId: 0, h: "center", v: "center", wrap: 0 },
            // 3: Republic Top
            { key: "REP_TOP", numFmtId: 0, fontId: 3, fillId: 0, borderId: 0, h: "center", v: "center", wrap: 0 },
            // 4: Republic Motto
            { key: "REP_SUB", numFmtId: 0, fontId: 4, fillId: 0, borderId: 0, h: "center", v: "center", wrap: 0 },
            // 5: Main Report Title
            { key: "TITLE", numFmtId: 0, fontId: 5, fillId: 0, borderId: 0, h: "center", v: "center", wrap: 1 },
            // 6: Report Metadata Subtitle
            { key: "SUBTITLE", numFmtId: 0, fontId: 6, fillId: 0, borderId: 0, h: "center", v: "center", wrap: 1 },
            // 7: Table Header (Deep Navy, White Bold, Wrapped)
            { key: "TH", numFmtId: 0, fontId: 7, fillId: 2, borderId: 2, h: "center", v: "center", wrap: 1 },
            // 8..9: Text Left (Odd / Even Zebra)
            { key: "TD_TEXT_ODD", numFmtId: 0, fontId: 0, fillId: 0, borderId: 1, h: "left", v: "center", wrap: 1 },
            { key: "TD_TEXT_EVEN", numFmtId: 0, fontId: 0, fillId: 3, borderId: 1, h: "left", v: "center", wrap: 1 },
            // 10..11: Bold Employee Name Left (Odd / Even)
            { key: "TD_NAME_ODD", numFmtId: 0, fontId: 11, fillId: 0, borderId: 1, h: "left", v: "center", wrap: 1 },
            { key: "TD_NAME_EVEN", numFmtId: 0, fontId: 11, fillId: 3, borderId: 1, h: "left", v: "center", wrap: 1 },
            // 12..13: Employee Code Centered Navy Bold (Odd / Even)
            { key: "TD_CODE_ODD", numFmtId: 0, fontId: 8, fillId: 0, borderId: 1, h: "center", v: "center", wrap: 0 },
            { key: "TD_CODE_EVEN", numFmtId: 0, fontId: 8, fillId: 3, borderId: 1, h: "center", v: "center", wrap: 0 },
            // 14..15: Centered Text (STT / Period MM/YYYY) (Odd / Even)
            { key: "TD_CENTER_ODD", numFmtId: 0, fontId: 0, fillId: 0, borderId: 1, h: "center", v: "center", wrap: 0 },
            { key: "TD_CENTER_EVEN", numFmtId: 0, fontId: 0, fillId: 3, borderId: 1, h: "center", v: "center", wrap: 0 },
            // 16..17: Centered Integer (#,##0) (Odd / Even)
            { key: "TD_INT_ODD", numFmtId: 3, fontId: 0, fillId: 0, borderId: 1, h: "center", v: "center", wrap: 0 },
            { key: "TD_INT_EVEN", numFmtId: 3, fontId: 0, fillId: 3, borderId: 1, h: "center", v: "center", wrap: 0 },
            // 18..19: Accounting VND (#,##0;(#,##0);"-") (Odd / Even)
            { key: "TD_MONEY_ODD", numFmtId: 164, fontId: 0, fillId: 0, borderId: 1, h: "right", v: "center", wrap: 0 },
            { key: "TD_MONEY_EVEN", numFmtId: 164, fontId: 0, fillId: 3, borderId: 1, h: "right", v: "center", wrap: 0 },
            // 20..21: Accounting VND Bold Navy (Monthly Total) (Odd / Even)
            { key: "TD_MONEY_BOLD_ODD", numFmtId: 164, fontId: 8, fillId: 0, borderId: 1, h: "right", v: "center", wrap: 0 },
            { key: "TD_MONEY_BOLD_EVEN", numFmtId: 164, fontId: 8, fillId: 3, borderId: 1, h: "right", v: "center", wrap: 0 },
            // 22..23: Salary Coefficient (0.00;(0.00);"-") (Odd / Even)
            { key: "TD_COEF_ODD", numFmtId: 165, fontId: 0, fillId: 0, borderId: 1, h: "right", v: "center", wrap: 0 },
            { key: "TD_COEF_EVEN", numFmtId: 165, fontId: 0, fillId: 3, borderId: 1, h: "right", v: "center", wrap: 0 },
            // 24..25: Status Badges (Active Emerald / Deleted Rose)
            { key: "STATUS_ACTIVE", numFmtId: 0, fontId: 9, fillId: 5, borderId: 1, h: "center", v: "center", wrap: 0 },
            { key: "STATUS_DELETED", numFmtId: 0, fontId: 10, fillId: 6, borderId: 1, h: "center", v: "center", wrap: 0 },
            // 26..28: Summary Total Row (Soft Royal Blue, Double Bottom Border)
            { key: "TOTAL_LABEL", numFmtId: 0, fontId: 8, fillId: 4, borderId: 3, h: "center", v: "center", wrap: 0 },
            { key: "TOTAL_INT", numFmtId: 3, fontId: 8, fillId: 4, borderId: 3, h: "center", v: "center", wrap: 0 },
            { key: "TOTAL_MONEY", numFmtId: 164, fontId: 8, fillId: 4, borderId: 3, h: "right", v: "center", wrap: 0 },
            // 29..31: Footer Signatures
            { key: "SIG_DATE", numFmtId: 0, fontId: 6, fillId: 0, borderId: 0, h: "center", v: "center", wrap: 0 },
            { key: "SIG_TITLE", numFmtId: 0, fontId: 11, fillId: 0, borderId: 0, h: "center", v: "center", wrap: 0 },
            { key: "SIG_NOTE", numFmtId: 0, fontId: 12, fillId: 0, borderId: 0, h: "center", v: "center", wrap: 0 }
        ];

        const S = {};
        xfDefs.forEach((d, idx) => {
            if (d.key) S[d.key] = idx;
        });

        const cellXfsXml = xfDefs.map(d =>
            `<xf numFmtId="${d.numFmtId}" fontId="${d.fontId}" fillId="${d.fillId}" borderId="${d.borderId}" xfId="0" applyNumberFormat="1" applyFont="1" applyFill="1" applyBorder="1" applyAlignment="1">` +
            `<alignment horizontal="${d.h}" vertical="${d.v}" wrapText="${d.wrap}"/></xf>`
        ).join("");

        const stylesXml = `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<styleSheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
  <numFmts count="2">
    <numFmt numFmtId="164" formatCode="#,##0;(#,##0);&quot;-&quot;"/>
    <numFmt numFmtId="165" formatCode="0.00;(0.00);&quot;-&quot;"/>
  </numFmts>
  <fonts count="13">
    <font><sz val="11"/><color rgb="FF0F172A"/><name val="Times New Roman"/><family val="1"/></font>
    <font><sz val="11"/><color rgb="FF1E3A8A"/><name val="Times New Roman"/><family val="1"/></font>
    <font><b/><u/><sz val="11"/><color rgb="FF1E3A8A"/><name val="Times New Roman"/><family val="1"/></font>
    <font><b/><sz val="11"/><color rgb="FF0F172A"/><name val="Times New Roman"/><family val="1"/></font>
    <font><b/><u/><sz val="11"/><color rgb="FF0F172A"/><name val="Times New Roman"/><family val="1"/></font>
    <font><b/><sz val="15"/><color rgb="FF1E3A8A"/><name val="Times New Roman"/><family val="1"/></font>
    <font><i/><sz val="11"/><color rgb="FF334155"/><name val="Times New Roman"/><family val="1"/></font>
    <font><b/><sz val="11"/><color rgb="FFFFFFFF"/><name val="Times New Roman"/><family val="1"/></font>
    <font><b/><sz val="11"/><color rgb="FF1E3A8A"/><name val="Times New Roman"/><family val="1"/></font>
    <font><b/><sz val="10.5"/><color rgb="FF166534"/><name val="Times New Roman"/><family val="1"/></font>
    <font><b/><sz val="10.5"/><color rgb="FF991B1B"/><name val="Times New Roman"/><family val="1"/></font>
    <font><b/><sz val="11"/><color rgb="FF0F172A"/><name val="Times New Roman"/><family val="1"/></font>
    <font><i/><sz val="10"/><color rgb="FF475569"/><name val="Times New Roman"/><family val="1"/></font>
  </fonts>
  <fills count="7">
    <fill><patternFill patternType="none"/></fill>
    <fill><patternFill patternType="gray125"/></fill>
    <fill><patternFill patternType="solid"><fgColor rgb="FF1E3A8A"/></patternFill></fill>
    <fill><patternFill patternType="solid"><fgColor rgb="FFF8FAFC"/></patternFill></fill>
    <fill><patternFill patternType="solid"><fgColor rgb="FFDBEAFE"/></patternFill></fill>
    <fill><patternFill patternType="solid"><fgColor rgb="FFDCFCE7"/></patternFill></fill>
    <fill><patternFill patternType="solid"><fgColor rgb="FFFEE2E2"/></patternFill></fill>
  </fills>
  <borders count="4">
    <border><left/><right/><top/><bottom/><diagonal/></border>
    <border>
      <left style="thin"><color rgb="FFCBD5E1"/></left>
      <right style="thin"><color rgb="FFCBD5E1"/></right>
      <top style="thin"><color rgb="FFCBD5E1"/></top>
      <bottom style="thin"><color rgb="FFCBD5E1"/></bottom>
      <diagonal/>
    </border>
    <border>
      <left style="thin"><color rgb="FF93C5FD"/></left>
      <right style="thin"><color rgb="FF93C5FD"/></right>
      <top style="medium"><color rgb="FF1E3A8A"/></top>
      <bottom style="medium"><color rgb="FF1E3A8A"/></bottom>
      <diagonal/>
    </border>
    <border>
      <left style="thin"><color rgb="FF93C5FD"/></left>
      <right style="thin"><color rgb="FF93C5FD"/></right>
      <top style="medium"><color rgb="FF1E3A8A"/></top>
      <bottom style="double"><color rgb="FF1E3A8A"/></bottom>
      <diagonal/>
    </border>
  </borders>
  <cellStyleXfs count="1">
    <xf numFmtId="0" fontId="0" fillId="0" borderId="0"/>
  </cellStyleXfs>
  <cellXfs count="${xfDefs.length}">
    ${cellXfsXml}
  </cellXfs>
  <cellStyles count="1">
    <cellStyle name="Normal" xfId="0" builtinId="0"/>
  </cellStyles>
</styleSheet>`;

        return { S, stylesXml };
    }

    function createXlsxSheetModel(colWidths) {
        const rowsMap = new Map();
        const merges = [];

        function ensureRow(r, height) {
            if (!rowsMap.has(r)) {
                rowsMap.set(r, { r, height: height || null, cells: new Map() });
            } else if (height) {
                rowsMap.get(r).height = height;
            }
            return rowsMap.get(r);
        }

        function setStr(r, c, text, styleId, height) {
            const row = ensureRow(r, height);
            row.cells.set(c, { type: "str", v: String(text ?? ""), s: styleId ?? 0 });
        }

        function setNum(r, c, num, styleId, height) {
            const row = ensureRow(r, height);
            const clean = Number.isFinite(Number(num)) ? Number(num) : 0;
            row.cells.set(c, { type: "num", v: clean, s: styleId ?? 0 });
        }

        function setFormula(r, c, formula, cachedVal, styleId, height) {
            const row = ensureRow(r, height);
            const clean = Number.isFinite(Number(cachedVal)) ? Number(cachedVal) : 0;
            row.cells.set(c, { type: "formula", f: formula, v: clean, s: styleId ?? 0 });
        }

        function setEmpty(r, c, styleId, height) {
            const row = ensureRow(r, height);
            row.cells.set(c, { type: "empty", s: styleId ?? 0 });
        }

        function mergeStr(r, cStart, cEnd, text, styleId, height) {
            setStr(r, cStart, text, styleId, height);
            for (let c = cStart + 1; c <= cEnd; c++) {
                setEmpty(r, c, styleId);
            }
            if (cEnd > cStart) {
                merges.push(`${xlsxColName(cStart)}${r}:${xlsxColName(cEnd)}${r}`);
            }
        }

        function toWorksheetXml({ freezeRow = 7, autoFilterRef = "" } = {}) {
            const numCols = colWidths.length;
            const sortedRowNums = Array.from(rowsMap.keys()).sort((a, b) => a - b);
            const maxRow = sortedRowNums.length > 0 ? sortedRowNums[sortedRowNums.length - 1] : 1;
            const lastColLetter = xlsxColName(numCols);

            const colsXml = colWidths.map((w, idx) =>
                `<col min="${idx + 1}" max="${idx + 1}" width="${w}" customWidth="1"/>`
            ).join("");

            const rowsXml = sortedRowNums.map(rNum => {
                const rowObj = rowsMap.get(rNum);
                const htAttr = rowObj.height ? ` ht="${rowObj.height}" customHeight="1"` : "";
                const sortedCols = Array.from(rowObj.cells.keys()).sort((a, b) => a - b);

                const cellsXml = sortedCols.map(cNum => {
                    const ref = `${xlsxColName(cNum)}${rNum}`;
                    const cell = rowObj.cells.get(cNum);
                    const sAttr = ` s="${cell.s}"`;

                    if (cell.type === "empty") {
                        return `<c r="${ref}"${sAttr}/>`;
                    }
                    if (cell.type === "num") {
                        return `<c r="${ref}"${sAttr} t="n"><v>${cell.v}</v></c>`;
                    }
                    if (cell.type === "formula") {
                        return `<c r="${ref}"${sAttr} t="n"><f>${escapeXml(cell.f)}</f><v>${cell.v}</v></c>`;
                    }
                    const preserve = /^\s|\s$/.test(cell.v) ? ` xml:space="preserve"` : "";
                    return `<c r="${ref}"${sAttr} t="inlineStr"><is><t${preserve}>${escapeXml(cell.v)}</t></is></c>`;
                }).join("");

                return `<row r="${rNum}"${htAttr}>${cellsXml}</row>`;
            }).join("");

            const freezeTopLeft = `A${freezeRow + 1}`;
            const autoFilterXml = autoFilterRef ? `<autoFilter ref="${autoFilterRef}"/>` : "";
            const mergesXml = merges.length > 0
                ? `<mergeCells count="${merges.length}">${merges.map(m => `<mergeCell ref="${m}"/>`).join("")}</mergeCells>`
                : "";

            return `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<worksheet xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main">
  <sheetPr><pageSetUpPr fitToPage="1"/></sheetPr>
  <dimension ref="A1:${lastColLetter}${maxRow}"/>
  <sheetViews>
    <sheetView showGridLines="1" workbookViewId="0">
      <pane ySplit="${freezeRow}" topLeftCell="${freezeTopLeft}" activePane="bottomLeft" state="frozen"/>
      <selection pane="bottomLeft" activeCell="${freezeTopLeft}" sqref="${freezeTopLeft}"/>
    </sheetView>
  </sheetViews>
  <sheetFormatPr defaultRowHeight="20"/>
  <cols>${colsXml}</cols>
  <sheetData>${rowsXml}</sheetData>
  ${autoFilterXml}
  ${mergesXml}
  <pageMargins left="0.35" right="0.35" top="0.5" bottom="0.5" header="0.25" footer="0.25"/>
  <pageSetup paperSize="9" orientation="landscape" fitToWidth="1" fitToHeight="0"/>
</worksheet>`;
        }

        return { setStr, setNum, setFormula, setEmpty, mergeStr, toWorksheetXml };
    }

    function triggerXlsxDownload(sheetName, worksheetXml, stylesXml, fileName) {
        const contentTypesXml = `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Types xmlns="http://schemas.openxmlformats.org/package/2006/content-types">
  <Default Extension="rels" ContentType="application/vnd.openxmlformats-package.relationships+xml"/>
  <Default Extension="xml" ContentType="application/xml"/>
  <Override PartName="/xl/workbook.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml"/>
  <Override PartName="/xl/worksheets/sheet1.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml"/>
  <Override PartName="/xl/styles.xml" ContentType="application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml"/>
</Types>`;

        const rootRelsXml = `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument" Target="xl/workbook.xml"/>
</Relationships>`;

        const workbookRelsXml = `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<Relationships xmlns="http://schemas.openxmlformats.org/package/2006/relationships">
  <Relationship Id="rId1" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet" Target="worksheets/sheet1.xml"/>
  <Relationship Id="rId2" Type="http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles" Target="styles.xml"/>
</Relationships>`;

        const workbookXml = `<?xml version="1.0" encoding="UTF-8" standalone="yes"?>
<workbook xmlns="http://schemas.openxmlformats.org/spreadsheetml/2006/main" xmlns:r="http://schemas.openxmlformats.org/officeDocument/2006/relationships">
  <sheets>
    <sheet name="${escapeXml(sheetName)}" sheetId="1" r:id="rId1"/>
  </sheets>
  <calcPr fullCalcOnLoad="1"/>
</workbook>`;

        const blob = buildZipStoreBlob([
            { path: "[Content_Types].xml", content: contentTypesXml },
            { path: "_rels/.rels", content: rootRelsXml },
            { path: "xl/workbook.xml", content: workbookXml },
            { path: "xl/_rels/workbook.xml.rels", content: workbookRelsXml },
            { path: "xl/styles.xml", content: stylesXml },
            { path: "xl/worksheets/sheet1.xml", content: worksheetXml }
        ]);

        const url = URL.createObjectURL(blob);
        const link = document.createElement("a");
        link.href = url;
        link.setAttribute("download", fileName);
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
        setTimeout(() => URL.revokeObjectURL(url), 1500);
    }

    function exportInsuranceExcelCsv(type) {
        const isBhxh = type === "BHXH";
        const list = getSortedInsuranceList(type);

        if (!list || list.length === 0) {
            showToast(`Không có dữ liệu ${type} nào trong danh sách hiện tại để xuất Excel.`, true);
            return;
        }

        const { S, stylesXml } = createMiseduXlsxStyleRegistry();

        // 18 columns (A -> R) tuned so no text, date, or large VND total is ever truncated or shown as 1.05E+08
        const colWidths = [
            6.5,  // A: STT
            12.5, // B: Mã cán bộ
            24,   // C: Họ và tên
            26,   // D: Đơn vị trực thuộc
            26,   // E: Đơn vị tham gia bảo hiểm
            12,   // F: Từ tháng
            12,   // G: Đến tháng
            13,   // H: Số tháng đóng
            21,   // I: Hình thức lương
            17,   // J: Hệ số / Lương gốc
            14.5, // K: Phụ cấp gốc
            21,   // L: Lương căn cứ đóng (VNĐ)
            21,   // M: Cá nhân đóng
            21,   // N: Đơn vị đóng
            22.5, // O: Tổng trích nộp / tháng
            24,   // P: Tổng lũy kế cả kỳ
            16,   // Q: Trạng thái
            26    // R: Chứng từ minh chứng
        ];

        const sheet = createXlsxSheetModel(colWidths);
        const now = new Date();
        const nowText = formatDateTimeVi(now.toISOString());

        // Official Vietnamese Administrative Header (Rows 1-2)
        sheet.mergeStr(1, 1, 6, "HỆ THỐNG QUẢN TRỊ ĐẠI HỌC MIS.EDU", S.ORG_TOP, 19);
        sheet.mergeStr(1, 12, 18, "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM", S.REP_TOP, 19);
        sheet.mergeStr(2, 1, 6, "PHÒNG TỔ CHỨC – HÀNH CHÍNH", S.ORG_SUB, 20);
        sheet.mergeStr(2, 12, 18, "Độc lập – Tự do – Hạnh phúc", S.REP_SUB, 20);

        // Main Title & Metadata Subtitle (Rows 4-5)
        const title = isBhxh
            ? "BẢNG KÊ ĐỐI SOÁT QUÁ TRÌNH TRÍCH NỘP BẢO HIỂM XÃ HỘI (BHXH)"
            : "BẢNG KÊ ĐỐI SOÁT QUÁ TRÌNH TRÍCH NỘP BẢO HIỂM Y TẾ (BHYT)";
        sheet.mergeStr(4, 1, 18, title, S.TITLE, 30);
        sheet.mergeStr(
            5, 1, 18,
            `Thời điểm kết xuất: ${nowText}   |   Tổng số bản ghi: ${list.length}   |   Mức lương cơ sở quy đổi: 2.340.000 VNĐ`,
            S.SUBTITLE,
            20
        );

        // Table Header Row (Row 7)
        const headers = [
            "STT",
            "Mã cán bộ",
            "Họ và tên",
            "Đơn vị trực thuộc",
            "Đơn vị tham gia BH",
            "Từ tháng",
            "Đến tháng",
            "Số tháng đóng",
            "Hình thức lương",
            "Hệ số / Lương gốc",
            "Phụ cấp gốc",
            "Lương căn cứ đóng (VNĐ)",
            isBhxh ? "Cá nhân đóng 8%/tháng (VNĐ)" : "Cá nhân đóng 1,5%/tháng (VNĐ)",
            isBhxh ? "Đơn vị đóng 17,5%/tháng (VNĐ)" : "Đơn vị đóng 3,0%/tháng (VNĐ)",
            isBhxh ? "Tổng trích nộp 25,5%/tháng (VNĐ)" : "Tổng trích nộp 4,5%/tháng (VNĐ)",
            "Tổng lũy kế cả kỳ (VNĐ)",
            "Trạng thái",
            "Chứng từ minh chứng"
        ];
        headers.forEach((hText, idx) => {
            sheet.setStr(7, idx + 1, hText, S.TH, 34);
        });

        const empRate = isBhxh ? "0.08" : "0.015";
        const orgRate = isBhxh ? "0.175" : "0.03";
        const startDataRow = 8;

        let sumMonths = 0;
        let sumBase = 0;
        let sumEmp = 0;
        let sumOrg = 0;
        let sumMonthly = 0;
        let sumAll = 0;

        list.forEach((item, index) => {
            const r = startDataRow + index;
            const isEven = index % 2 === 1;
            const salaryType = Number(item.salaryValueType) === 2 ? 2 : 1;
            const allowType = Number(item.allowanceValueType || item.salaryValueType) === 2 ? 2 : 1;
            const isActive = Number(item.isActived) === 1;

            const modeText = salaryType === 2 ? "Hệ số lương" : "Lương hợp đồng (VNĐ)";
            const statusText = isActive ? "Đang sử dụng" : "Đã xóa";
            const proofName = item.evidenceFileName || (item.proofFilePath ? item.proofFilePath.split("/").pop() : "Chưa đính kèm");

            const monthsVal = Number(item.totalMonths || 0);
            const salaryRaw = Number(item.salaryValue || 0);
            const allowRaw = Number(item.allowanceValue || 0);
            const baseVal = Math.round(Number(item.baseSalary || 0));
            const empVal = Math.round(Number(item.employeeContribution || 0));
            const orgVal = Math.round(Number(item.employerContribution || 0));
            const monthlyVal = Math.round(Number(item.totalMonthlyContribution || 0));
            const allVal = Math.round(Number(item.totalContributionAllMonths || 0));

            sumMonths += monthsVal;
            sumBase += baseVal;
            sumEmp += empVal;
            sumOrg += orgVal;
            sumMonthly += monthlyVal;
            sumAll += allVal;

            const sCenter = isEven ? S.TD_CENTER_EVEN : S.TD_CENTER_ODD;
            const sCode = isEven ? S.TD_CODE_EVEN : S.TD_CODE_ODD;
            const sName = isEven ? S.TD_NAME_EVEN : S.TD_NAME_ODD;
            const sText = isEven ? S.TD_TEXT_EVEN : S.TD_TEXT_ODD;
            const sInt = isEven ? S.TD_INT_EVEN : S.TD_INT_ODD;
            const sMoney = isEven ? S.TD_MONEY_EVEN : S.TD_MONEY_ODD;
            const sMoneyBold = isEven ? S.TD_MONEY_BOLD_EVEN : S.TD_MONEY_BOLD_ODD;
            const sCoef = isEven ? S.TD_COEF_EVEN : S.TD_COEF_ODD;

            sheet.setNum(r, 1, index + 1, sInt, 24);
            sheet.setStr(r, 2, item.employeeCode || "", sCode);
            sheet.setStr(r, 3, item.employeeFullName || "", sName);
            sheet.setStr(r, 4, item.departmentName || "", sText);
            sheet.setStr(r, 5, item.unitName || "", sText);
            // Stored explicitly as inlineStr MM/YYYY so Excel never mangles "06/2023" into "Jun-23"
            sheet.setStr(r, 6, formatMonthVi(item.fromMonth), sCenter);
            sheet.setStr(r, 7, item.toMonth ? formatMonthVi(item.toMonth) : "Hiện tại", sCenter);
            sheet.setNum(r, 8, monthsVal, sInt);
            sheet.setStr(r, 9, modeText, sText);
            sheet.setNum(r, 10, salaryRaw, salaryType === 2 ? sCoef : sMoney);
            sheet.setNum(r, 11, allowRaw, allowType === 2 ? sCoef : sMoney);

            // Live Excel formulas matching Backend InsuranceCalculationService rounding rules
            const salFormulaPart = salaryType === 2 ? `ROUND(J${r}*2340000,0)` : `ROUND(J${r},0)`;
            const allowFormulaPart = allowType === 2 ? `ROUND(K${r}*2340000,0)` : `ROUND(K${r},0)`;
            sheet.setFormula(r, 12, `${salFormulaPart}+${allowFormulaPart}`, baseVal, sMoney);
            sheet.setFormula(r, 13, `ROUND(L${r}*${empRate},0)`, empVal, sMoney);
            sheet.setFormula(r, 14, `ROUND(L${r}*${orgRate},0)`, orgVal, sMoney);
            sheet.setFormula(r, 15, `M${r}+N${r}`, monthlyVal, sMoneyBold);
            sheet.setFormula(r, 16, `O${r}*H${r}`, allVal, sMoney);

            sheet.setStr(r, 17, statusText, isActive ? S.STATUS_ACTIVE : S.STATUS_DELETED);
            sheet.setStr(r, 18, proofName, sText);
        });

        const endDataRow = startDataRow + list.length - 1;
        const totalRow = endDataRow + 1;

        // TỔNG CỘNG Summary Row with real Excel SUM() formulas & double bottom accounting border
        sheet.mergeStr(totalRow, 1, 7, "TỔNG CỘNG", S.TOTAL_LABEL, 27);
        sheet.setFormula(totalRow, 8, `SUM(H${startDataRow}:H${endDataRow})`, sumMonths, S.TOTAL_INT);
        sheet.setEmpty(totalRow, 9, S.TOTAL_LABEL);
        sheet.setEmpty(totalRow, 10, S.TOTAL_LABEL);
        sheet.setEmpty(totalRow, 11, S.TOTAL_LABEL);
        sheet.setFormula(totalRow, 12, `SUM(L${startDataRow}:L${endDataRow})`, sumBase, S.TOTAL_MONEY);
        sheet.setFormula(totalRow, 13, `SUM(M${startDataRow}:M${endDataRow})`, sumEmp, S.TOTAL_MONEY);
        sheet.setFormula(totalRow, 14, `SUM(N${startDataRow}:N${endDataRow})`, sumOrg, S.TOTAL_MONEY);
        sheet.setFormula(totalRow, 15, `SUM(O${startDataRow}:O${endDataRow})`, sumMonthly, S.TOTAL_MONEY);
        sheet.setFormula(totalRow, 16, `SUM(P${startDataRow}:P${endDataRow})`, sumAll, S.TOTAL_MONEY);
        sheet.setEmpty(totalRow, 17, S.TOTAL_LABEL);
        sheet.setEmpty(totalRow, 18, S.TOTAL_LABEL);

        // Official Signature Block
        const sigDateRow = totalRow + 2;
        const dd = String(now.getDate()).padStart(2, "0");
        const mm = String(now.getMonth() + 1).padStart(2, "0");
        const yyyy = now.getFullYear();

        sheet.mergeStr(sigDateRow, 13, 18, `Ngày ${dd} tháng ${mm} năm ${yyyy}`, S.SIG_DATE, 20);
        sheet.mergeStr(sigDateRow + 1, 2, 5, "NGƯỜI LẬP BẢNG KÊ", S.SIG_TITLE, 20);
        sheet.mergeStr(sigDateRow + 1, 8, 11, "KẾ TOÁN ĐỐI SOÁT", S.SIG_TITLE, 20);
        sheet.mergeStr(sigDateRow + 1, 13, 18, "TRƯỞNG PHÒNG TỔ CHỨC – HÀNH CHÍNH", S.SIG_TITLE, 20);

        sheet.mergeStr(sigDateRow + 2, 2, 5, "(Ký, ghi rõ họ tên)", S.SIG_NOTE, 18);
        sheet.mergeStr(sigDateRow + 2, 8, 11, "(Ký, kiểm tra số liệu)", S.SIG_NOTE, 18);
        sheet.mergeStr(sigDateRow + 2, 13, 18, "(Ký tên, đóng dấu)", S.SIG_NOTE, 18);

        const worksheetXml = sheet.toWorksheetXml({
            freezeRow: 7,
            autoFilterRef: `A7:R${endDataRow}`
        });

        const fileName = `MIS_EDU_BangKe_${type}_${getTimestampFileSlug()}.xlsx`;
        triggerXlsxDownload(`BangKe_${type}`, worksheetXml, stylesXml, fileName);
        showToast(`Đã xuất bảng kê Excel chuẩn (.xlsx): ${fileName} (${list.length} bản ghi).`);
    }

    function exportEmployeesExcelCsv() {
        const list = state.allEmployeesList || [];
        if (list.length === 0) {
            showToast("Không có dữ liệu hồ sơ cán bộ để xuất Excel.", true);
            return;
        }

        const { S, stylesXml } = createMiseduXlsxStyleRegistry();
        const colWidths = [
            6.5,  // A: STT
            12.5, // B: Mã cán bộ
            24,   // C: Họ và tên
            11,   // D: Giới tính
            13.5, // E: Ngày sinh
            27,   // F: Email công vụ
            15,   // G: Số điện thoại
            26,   // H: Đơn vị / Khoa
            20,   // I: Chức vụ
            18,   // J: Học hàm
            22,   // K: Chức danh khoa học
            25,   // L: Hình thức hưởng lương
            16    // M: Trạng thái
        ];

        const sheet = createXlsxSheetModel(colWidths);
        const now = new Date();
        const nowText = formatDateTimeVi(now.toISOString());

        sheet.mergeStr(1, 1, 5, "HỆ THỐNG QUẢN TRỊ ĐẠI HỌC MIS.EDU", S.ORG_TOP, 19);
        sheet.mergeStr(1, 9, 13, "CỘNG HÒA XÃ HỘI CHỦ NGHĨA VIỆT NAM", S.REP_TOP, 19);
        sheet.mergeStr(2, 1, 5, "PHÒNG TỔ CHỨC – HÀNH CHÍNH", S.ORG_SUB, 20);
        sheet.mergeStr(2, 9, 13, "Độc lập – Tự do – Hạnh phúc", S.REP_SUB, 20);

        sheet.mergeStr(4, 1, 13, "DANH SÁCH HỒ SƠ CÁN BỘ – GIẢNG VIÊN THAM GIA BẢO HIỂM", S.TITLE, 30);
        sheet.mergeStr(
            5, 1, 13,
            `Thời điểm kết xuất: ${nowText}   |   Tổng số hồ sơ cán bộ: ${list.length}`,
            S.SUBTITLE,
            20
        );

        const headers = [
            "STT",
            "Mã cán bộ",
            "Họ và tên",
            "Giới tính",
            "Ngày sinh",
            "Email công vụ",
            "Số điện thoại",
            "Đơn vị / Khoa",
            "Chức vụ",
            "Học hàm",
            "Chức danh khoa học",
            "Hình thức hưởng lương",
            "Trạng thái"
        ];
        headers.forEach((hText, idx) => {
            sheet.setStr(7, idx + 1, hText, S.TH, 32);
        });

        const startDataRow = 8;
        list.forEach((emp, idx) => {
            const r = startDataRow + idx;
            const isEven = idx % 2 === 1;
            const isActive = Number(emp.isActived) === 1;

            const sCenter = isEven ? S.TD_CENTER_EVEN : S.TD_CENTER_ODD;
            const sCode = isEven ? S.TD_CODE_EVEN : S.TD_CODE_ODD;
            const sName = isEven ? S.TD_NAME_EVEN : S.TD_NAME_ODD;
            const sText = isEven ? S.TD_TEXT_EVEN : S.TD_TEXT_ODD;
            const sInt = isEven ? S.TD_INT_EVEN : S.TD_INT_ODD;

            sheet.setNum(r, 1, idx + 1, sInt, 24);
            sheet.setStr(r, 2, emp.employeeCode || "", sCode);
            sheet.setStr(r, 3, emp.fullName || "", sName);
            sheet.setStr(r, 4, emp.gender || "", sCenter);
            sheet.setStr(r, 5, formatDateVi(emp.dateOfBirth), sCenter);
            sheet.setStr(r, 6, emp.email || "", sText);
            sheet.setStr(r, 7, emp.phoneNumber || "", sCenter);
            sheet.setStr(r, 8, emp.departmentName || "", sText);
            sheet.setStr(r, 9, emp.positionName || "", sText);
            sheet.setStr(r, 10, emp.academicRankName || "", sText);
            sheet.setStr(r, 11, emp.scientificTitleName || "", sText);
            sheet.setStr(r, 12, emp.salaryBenefitMethodName || "", sText);
            sheet.setStr(r, 13, isActive ? "Đang sử dụng" : "Đã xóa", isActive ? S.STATUS_ACTIVE : S.STATUS_DELETED);
        });

        const endDataRow = startDataRow + list.length - 1;
        const totalRow = endDataRow + 1;
        sheet.mergeStr(totalRow, 1, 12, `TỔNG SỐ HỒ SƠ CÁN BỘ – GIẢNG VIÊN: ${list.length} NHÂN SỰ`, S.TOTAL_LABEL, 26);
        sheet.setFormula(totalRow, 13, `COUNTA(C${startDataRow}:C${endDataRow})`, list.length, S.TOTAL_INT);

        const sigDateRow = totalRow + 2;
        const dd = String(now.getDate()).padStart(2, "0");
        const mm = String(now.getMonth() + 1).padStart(2, "0");
        const yyyy = now.getFullYear();

        sheet.mergeStr(sigDateRow, 9, 13, `Ngày ${dd} tháng ${mm} năm ${yyyy}`, S.SIG_DATE, 20);
        sheet.mergeStr(sigDateRow + 1, 2, 5, "NGƯỜI LẬP DANH SÁCH", S.SIG_TITLE, 20);
        sheet.mergeStr(sigDateRow + 1, 9, 13, "TRƯỞNG PHÒNG TỔ CHỨC – HÀNH CHÍNH", S.SIG_TITLE, 20);
        sheet.mergeStr(sigDateRow + 2, 2, 5, "(Ký, ghi rõ họ tên)", S.SIG_NOTE, 18);
        sheet.mergeStr(sigDateRow + 2, 9, 13, "(Ký tên, đóng dấu)", S.SIG_NOTE, 18);

        const worksheetXml = sheet.toWorksheetXml({
            freezeRow: 7,
            autoFilterRef: `A7:M${endDataRow}`
        });

        const fileName = `MIS_EDU_DanhSach_CanBo_${getTimestampFileSlug()}.xlsx`;
        triggerXlsxDownload("HoSo_CanBo", worksheetXml, stylesXml, fileName);
        showToast(`Đã xuất danh sách cán bộ Excel chuẩn (.xlsx): ${fileName} thành công.`);
    }

    // ==================== THEME MANAGEMENT ====================
    function applyTheme(theme) {
        const resolved = theme === "dark" ? "dark" : "light";
        document.documentElement.setAttribute("data-theme", resolved);
        const moonIcon = document.getElementById("icon-theme-moon");
        const sunIcon = document.getElementById("icon-theme-sun");
        if (moonIcon && sunIcon) {
            moonIcon.style.display = resolved === "dark" ? "none" : "block";
            sunIcon.style.display = resolved === "dark" ? "block" : "none";
        }
        try {
            localStorage.setItem("misedu-theme", resolved);
        } catch {
            // ignore
        }
    }

    function initTheme() {
        let saved = "light";
        try {
            saved = localStorage.getItem("misedu-theme") || "light";
        } catch {
            saved = "light";
        }
        applyTheme(saved);
    }

    // ==================== HTTP CLIENT ====================
    async function apiRequest(url, options = {}) {
        const fetchOptions = {
            method: options.method || "GET",
            headers: {
                "Accept": "application/json",
                ...(options.body ? { "Content-Type": "application/json" } : {})
            },
            ...(options.body ? { body: JSON.stringify(options.body) } : {})
        };

        const response = await fetch(url, fetchOptions);
        let payload = null;
        try {
            payload = await response.json();
        } catch {
            payload = null;
        }

        if (!response.ok || (payload && payload.isSuccess === false)) {
            const err = new Error(
                (payload && payload.errorMessage) || `Không thể thực hiện thao tác (Mã lỗi ${response.status}).`
            );
            err.statusCode = (payload && payload.statusCode) || response.status;
            err.errorCode = (payload && payload.errorCode) || `HTTP_${response.status}`;
            err.errors = (payload && Array.isArray(payload.errors)) ? payload.errors : [];
            err.fieldErrors = (payload && payload.fieldErrors) ? payload.fieldErrors : null;
            throw err;
        }

        return payload ? payload.data : null;
    }

    function buildQueryUrl(basePath, paramsObj) {
        const params = new URLSearchParams();
        Object.entries(paramsObj).forEach(([key, val]) => {
            if (val !== undefined && val !== null && String(val).trim() !== "") {
                params.append(key, String(val).trim());
            }
        });
        const qs = params.toString();
        return qs ? `${basePath}?${qs}` : basePath;
    }

    // ==================== ACCESSIBLE MODAL & ERROR SUMMARY ====================
    function openModal(modalId, firstFocusId = null) {
        state.lastFocusedElement = document.activeElement;
        const el = document.getElementById(modalId);
        if (!el) return;
        el.classList.add("open");

        requestAnimationFrame(() => {
            const target = firstFocusId
                ? document.getElementById(firstFocusId)
                : el.querySelector("select, input:not([type='hidden']), textarea, button.btn-danger, button.modal-close");
            if (target && typeof target.focus === "function") {
                target.focus();
            }
        });
    }

    function closeModal(modalId) {
        const el = document.getElementById(modalId);
        if (el) el.classList.remove("open");
        if (state.lastFocusedElement && typeof state.lastFocusedElement.focus === "function") {
            state.lastFocusedElement.focus();
            state.lastFocusedElement = null;
        }
    }

    function clearFormError(prefix) {
        const box = document.getElementById(`${prefix}-error-box`);
        const codeEl = document.getElementById(`${prefix}-error-code`);
        const listEl = document.getElementById(`${prefix}-error-list`);
        if (box) box.classList.remove("visible");
        if (codeEl) codeEl.textContent = "";
        if (listEl) listEl.innerHTML = "";

        const map = FIELD_ID_MAP[prefix] || {};
        Object.values(map).forEach(inputId => {
            const inputEl = document.getElementById(inputId);
            if (inputEl) inputEl.removeAttribute("aria-invalid");
        });
    }

    function renderFormError(prefix, error) {
        const box = document.getElementById(`${prefix}-error-box`);
        const titleEl = document.getElementById(`${prefix}-error-title`);
        const codeEl = document.getElementById(`${prefix}-error-code`);
        const listEl = document.getElementById(`${prefix}-error-list`);
        if (!box || !listEl) return;

        if (titleEl) {
            titleEl.textContent = error.statusCode === 404
                ? "Không tìm thấy thông tin hồ sơ liên quan"
                : "Thông tin kê khai chưa hợp lệ";
        }

        if (codeEl) {
            codeEl.textContent = error.errorCode || "VALIDATION_ERROR";
            codeEl.style.display = error.errorCode ? "inline-block" : "none";
        }

        const map = FIELD_ID_MAP[prefix] || {};
        const itemsHtml = [];

        if (error.fieldErrors && typeof error.fieldErrors === "object") {
            Object.entries(error.fieldErrors).forEach(([fieldKey, arr]) => {
                const targetInputId = map[fieldKey];
                if (targetInputId) {
                    const inputEl = document.getElementById(targetInputId);
                    if (inputEl) inputEl.setAttribute("aria-invalid", "true");
                }
                if (Array.isArray(arr)) {
                    arr.forEach(msg => {
                        if (targetInputId) {
                            itemsHtml.push(`<li><a href="#${escapeHtml(targetInputId)}" data-focus-target="${escapeHtml(targetInputId)}">${escapeHtml(msg)}</a></li>`);
                        } else {
                            itemsHtml.push(`<li>${escapeHtml(msg)}</li>`);
                        }
                    });
                }
            });
        }

        if (itemsHtml.length === 0 && Array.isArray(error.errors) && error.errors.length > 0) {
            error.errors.forEach(m => itemsHtml.push(`<li>${escapeHtml(m)}</li>`));
        }

        if (itemsHtml.length === 0 && error.message) {
            itemsHtml.push(`<li>${escapeHtml(error.message)}</li>`);
        }

        listEl.innerHTML = itemsHtml.join("");
        box.classList.add("visible");
        box.focus();
    }

    // ==================== NAVIGATION ====================
    function closeMobileSidebar() {
        const sidebar = document.getElementById("app-sidebar");
        const menuBtn = document.getElementById("btn-mobile-menu");
        if (sidebar) sidebar.classList.remove("mobile-open");
        if (menuBtn) menuBtn.setAttribute("aria-expanded", "false");
    }

    function switchTab(tabId) {
        state.currentTabId = tabId;

        document.querySelectorAll(".nav-tab-btn").forEach(btn => {
            const isActive = btn.dataset.tab === tabId;
            btn.classList.toggle("active", isActive);
            if (isActive) {
                btn.setAttribute("aria-current", "page");
            } else {
                btn.removeAttribute("aria-current");
            }
        });

        document.querySelectorAll(".tab-panel").forEach(panel => {
            panel.classList.toggle("active", panel.id === tabId);
        });

        const bcEl = document.getElementById("breadcrumb-path");
        if (bcEl) {
            const label = BREADCRUMB_LABELS[tabId] || "Quản lý Bảo hiểm";
            bcEl.innerHTML = `Hệ thống MIS.EDU &nbsp;›&nbsp; Quản lý Nhân sự &nbsp;›&nbsp; <strong>${escapeHtml(label)}</strong>`;
        }

        closeMobileSidebar();

        if (tabId === "tab-dashboard") {
            loadDashboard();
        } else if (tabId === "tab-bhxh") {
            loadInsuranceList("BHXH");
        } else if (tabId === "tab-bhyt") {
            loadInsuranceList("BHYT");
        } else if (tabId === "tab-hrm") {
            loadEmployeesTable();
            loadCatalogTable();
        }
    }

    // ==================== SHARED DROPDOWN DATA ====================
    async function refreshReferenceData() {
        try {
            const [activeEmps, ranks, titles, methods] = await Promise.all([
                apiRequest(buildQueryUrl(API.employees, { isActived: 1 })),
                apiRequest(buildQueryUrl(API.catalogs.academicRank.endpoint, { isActived: 1 })),
                apiRequest(buildQueryUrl(API.catalogs.scientificTitle.endpoint, { isActived: 1 })),
                apiRequest(buildQueryUrl(API.catalogs.salaryBenefitMethod.endpoint, { isActived: 1 }))
            ]);

            state.activeEmployees = activeEmps || [];
            state.activeCatalogOptions.academicRank = ranks || [];
            state.activeCatalogOptions.scientificTitle = titles || [];
            state.activeCatalogOptions.salaryBenefitMethod = methods || [];

            document.getElementById("nav-badge-emp").textContent = state.activeEmployees.length;

            populateEmployeeDropdowns();
            populateEmployeeCatalogSelects();
        } catch (err) {
            showToast("Không thể tải dữ liệu danh mục: " + err.message, true);
        }
    }

    function populateEmployeeDropdowns() {
        const filterSelectIds = ["bhxh-filter-employee", "bhyt-filter-employee"];
        filterSelectIds.forEach(selId => {
            const sel = document.getElementById(selId);
            if (!sel) return;
            const currentVal = sel.value;
            sel.innerHTML = `<option value="">-- Tất cả nhân sự --</option>` +
                state.activeEmployees.map(e =>
                    `<option value="${e.id}">${escapeHtml(e.employeeCode)} - ${escapeHtml(e.fullName)}</option>`
                ).join("");
            sel.value = currentVal;
        });

        const modalEmpSelect = document.getElementById("ins-employee-id");
        if (modalEmpSelect) {
            const prevVal = modalEmpSelect.value;
            modalEmpSelect.innerHTML = `<option value="0">-- Chọn cán bộ / giảng viên --</option>` +
                state.activeEmployees.map(e =>
                    `<option value="${e.id}">${escapeHtml(e.employeeCode)} - ${escapeHtml(e.fullName)} (${escapeHtml(e.departmentName)})</option>`
                ).join("");
            if (prevVal) modalEmpSelect.value = prevVal;
        }
    }

    function populateEmployeeCatalogSelects() {
        const fillSelect = (id, list, placeholder) => {
            const el = document.getElementById(id);
            if (!el) return;
            el.innerHTML = `<option value="0">${escapeHtml(placeholder)}</option>` +
                list.map(item => `<option value="${item.id}">${escapeHtml(item.name)}</option>`).join("");
        };

        fillSelect("emp-academic-rank", state.activeCatalogOptions.academicRank, "-- Chọn Học hàm --");
        fillSelect("emp-scientific-title", state.activeCatalogOptions.scientificTitle, "-- Chọn Chức danh khoa học --");
        fillSelect("emp-benefit-method", state.activeCatalogOptions.salaryBenefitMethod, "-- Chọn Hình thức hưởng lương --");
    }

    // ==================== TAB 1: DASHBOARD & BENTO ANALYTICS ====================
    function renderDashboardAnalytics(data) {
        const totalFund = Number(data.totalMonthlyInsuranceFund || 0);
        const bhxhFund = Number(data.monthlySocialInsuranceFund || 0);
        const bhytFund = Number(data.monthlyHealthInsuranceFund || 0);
        const orgFund = Number(data.totalMonthlyEmployerContribution || 0);
        const empFund = Number(data.totalMonthlyEmployeeContribution || 0);

        const bhxhPct = totalFund > 0 ? (bhxhFund / totalFund) * 100 : 0;
        const bhytPct = totalFund > 0 ? 100 - bhxhPct : 0;

        const orgPct = totalFund > 0 ? (orgFund / totalFund) * 100 : 0;
        const empPct = totalFund > 0 ? 100 - orgPct : 0;

        const bhxhLen = (bhxhPct / 100) * DONUT_CIRCUMFERENCE;
        const bhytLen = (bhytPct / 100) * DONUT_CIRCUMFERENCE;

        const bhxhCircle = document.getElementById("donut-bhxh-circle");
        const bhytCircle = document.getElementById("donut-bhyt-circle");
        if (bhxhCircle && bhytCircle) {
            bhxhCircle.setAttribute("stroke-dasharray", `${bhxhLen.toFixed(2)} ${DONUT_CIRCUMFERENCE.toFixed(2)}`);
            bhytCircle.setAttribute("stroke-dasharray", `${bhytLen.toFixed(2)} ${DONUT_CIRCUMFERENCE.toFixed(2)}`);
            bhytCircle.setAttribute("stroke-dashoffset", `-${bhxhLen.toFixed(2)}`);
        }

        document.getElementById("donut-center-pct").textContent = formatPctVi(bhxhPct);
        document.getElementById("lbl-chart-bhxh").textContent = `Quỹ BHXH: ${formatVnd(bhxhFund)} (${formatPctVi(bhxhPct)})`;
        document.getElementById("lbl-chart-bhyt").textContent = `Quỹ BHYT: ${formatVnd(bhytFund)} (${formatPctVi(bhytPct)})`;
        document.getElementById("bar-seg-bhxh").style.width = `${bhxhPct.toFixed(1)}%`;
        document.getElementById("bar-seg-bhyt").style.width = `${bhytPct.toFixed(1)}%`;

        document.getElementById("lbl-chart-org").textContent = `Đơn vị chi trả: ${formatVnd(orgFund)} (${formatPctVi(orgPct)})`;
        document.getElementById("lbl-chart-emp").textContent = `Cá nhân đóng: ${formatVnd(empFund)} (${formatPctVi(empPct)})`;
        document.getElementById("bar-seg-org").style.width = `${orgPct.toFixed(1)}%`;
        document.getElementById("bar-seg-emp").style.width = `${empPct.toFixed(1)}%`;
    }

    function renderDepartmentBreakdown(activeBhxh, activeBhyt) {
        const container = document.getElementById("dept-breakdown-list");
        if (!container) return;

        const deptMap = new Map();
        [...(activeBhxh || []), ...(activeBhyt || [])].forEach(item => {
            const dept = item.departmentName || item.unitName || "Đơn vị khác";
            deptMap.set(dept, (deptMap.get(dept) || 0) + Number(item.totalMonthlyContribution || 0));
        });

        const entries = Array.from(deptMap.entries())
            .sort((a, b) => b[1] - a[1])
            .slice(0, 4);

        if (entries.length === 0) {
            container.innerHTML = `<div class="empty-state" style="padding:16px;">Chưa có dữ liệu phân bổ theo đơn vị.</div>`;
            return;
        }

        const maxVal = Math.max(...entries.map(e => e[1]), 1);
        container.innerHTML = entries.map(([deptName, fund]) => {
            const widthPct = Math.max(6, (fund / maxVal) * 100);
            return `
                <div class="dept-bar-item">
                    <div class="dept-bar-head">
                        <span class="dept-bar-name" title="${escapeHtml(deptName)}">${escapeHtml(deptName)}</span>
                        <span class="dept-bar-val">${formatVnd(fund)}</span>
                    </div>
                    <div class="dept-bar-track">
                        <div class="dept-bar-fill" style="width:${widthPct.toFixed(1)}%;"></div>
                    </div>
                </div>
            `;
        }).join("");
    }

    async function loadDashboard() {
        const tbody = document.getElementById("tbody-recent-activities");
        try {
            const [data, activeBhxh, activeBhyt] = await Promise.all([
                apiRequest(API.dashboard),
                apiRequest(buildQueryUrl(API.bhxh, { isActived: 1 })),
                apiRequest(buildQueryUrl(API.bhyt, { isActived: 1 }))
            ]);

            if (!data) return;

            document.getElementById("kpi-total-employees").textContent = data.totalActiveEmployees;
            document.getElementById("kpi-active-bhxh").textContent = data.activeSocialInsuranceCount;
            document.getElementById("kpi-active-bhyt").textContent = data.activeHealthInsuranceCount;
            document.getElementById("kpi-sub-bhxh-fund").textContent = `Quỹ BHXH: ${formatVnd(data.monthlySocialInsuranceFund)}/tháng`;
            document.getElementById("kpi-sub-bhyt-fund").textContent = `Quỹ BHYT: ${formatVnd(data.monthlyHealthInsuranceFund)}/tháng`;
            document.getElementById("kpi-total-fund").textContent = formatVnd(data.totalMonthlyInsuranceFund);
            document.getElementById("kpi-emp-share").textContent = `Cá nhân đóng: ${formatVnd(data.totalMonthlyEmployeeContribution)}`;
            document.getElementById("kpi-org-share").textContent = `Đơn vị đóng: ${formatVnd(data.totalMonthlyEmployerContribution)}`;

            document.getElementById("nav-badge-emp").textContent = data.totalActiveEmployees;
            document.getElementById("nav-badge-bhxh").textContent = data.activeSocialInsuranceCount;
            document.getElementById("nav-badge-bhyt").textContent = data.activeHealthInsuranceCount;

            renderDashboardAnalytics(data);
            renderDepartmentBreakdown(activeBhxh, activeBhyt);

            const recents = data.recentActivities || [];
            if (recents.length === 0) {
                tbody.innerHTML = `<tr><td colspan="8" class="empty-state">Chưa có quá trình tham gia bảo hiểm nào trên hệ thống.</td></tr>`;
                return;
            }

            tbody.innerHTML = recents.map(item => {
                const typeBadge = item.insuranceType === "BHXH"
                    ? `<span class="badge badge-bhxh">BHXH</span>`
                    : `<span class="badge badge-bhyt">BHYT</span>`;

                const proofBtn = item.proofFilePath
                    ? `<button type="button" class="btn btn-soft-primary btn-sm"
                           data-action="view-proof"
                           data-path="${escapeHtml(item.proofFilePath)}"
                           data-title="${escapeHtml(item.insuranceType + " – " + item.employeeFullName)}"
                           data-period="${escapeHtml(item.periodDisplay)}">
                           ${SVG_ICONS.eye}<span>Xem minh chứng</span>
                       </button>`
                    : `<span class="emp-cell-meta">—</span>`;

                return `
                    <tr>
                        <td>${typeBadge}</td>
                        <td>
                            <div class="emp-profile-cell">
                                <div class="emp-avatar" aria-hidden="true">${escapeHtml(getInitials(item.employeeFullName))}</div>
                                <div>
                                    <button type="button" class="emp-link-btn"
                                        data-action="open-timeline"
                                        data-emp-id="${item.employeeId}"
                                        title="Xem Hồ sơ Timeline Bảo hiểm 360°">
                                        ${escapeHtml(item.employeeFullName)}
                                    </button>
                                    <div class="emp-cell-meta">Mã CB: ${escapeHtml(item.employeeCode)}</div>
                                </div>
                            </div>
                        </td>
                        <td>${escapeHtml(item.unitName)}</td>
                        <td><strong>${escapeHtml(item.periodDisplay)}</strong></td>
                        <td class="text-right"><span class="money-main">${formatVnd(item.baseSalary)}</span></td>
                        <td class="text-right"><span class="money-highlight">${formatVnd(item.totalMonthlyContribution)}</span></td>
                        <td class="text-center">${proofBtn}</td>
                        <td><span class="emp-cell-meta">${formatDateTimeVi(item.lastModifiedAt)}</span></td>
                    </tr>
                `;
            }).join("");
        } catch (err) {
            if (tbody) {
                tbody.innerHTML = `<tr><td colspan="8" class="empty-state">Không thể tải dữ liệu tổng hợp: ${escapeHtml(err.message)}</td></tr>`;
            }
        }
    }

    // ==================== TAB 2 & TAB 3: BHXH & BHYT (SORTING + PAGINATION + EXPORT) ====================
    function getSortedInsuranceList(type) {
        const rawList = type === "BHXH" ? state.bhxhList : state.bhytList;
        const view = state.tableView[type];
        const factor = view.sortDir === "asc" ? 1 : -1;

        return [...rawList].sort((a, b) => {
            const field = view.sortField;
            if (field === "employeeFullName") {
                return a.employeeFullName.localeCompare(b.employeeFullName, "vi") * factor;
            }
            if (field === "fromMonth") {
                return (new Date(a.fromMonth).getTime() - new Date(b.fromMonth).getTime()) * factor;
            }
            return (Number(a[field] || 0) - Number(b[field] || 0)) * factor;
        });
    }

    function updateSortHeaderIndicators(type) {
        const view = state.tableView[type];
        document.querySelectorAll(`.th-sort-btn[data-sort-table="${type}"]`).forEach(btn => {
            const isSorted = btn.dataset.sortField === view.sortField;
            btn.classList.toggle("sorted", isSorted);
            const indicator = btn.querySelector(".sort-indicator");
            if (indicator) {
                indicator.textContent = isSorted ? (view.sortDir === "asc" ? "↑" : "↓") : "↕";
            }
            const th = btn.closest("th");
            if (th) {
                th.setAttribute(
                    "aria-sort",
                    isSorted ? (view.sortDir === "asc" ? "ascending" : "descending") : "none"
                );
            }
        });
    }

    function updateInsuranceSummaryStrip(prefix, list) {
        const sumEmp = list.reduce((acc, x) => acc + Number(x.employeeContribution || 0), 0);
        const sumOrg = list.reduce((acc, x) => acc + Number(x.employerContribution || 0), 0);
        const sumTotal = list.reduce((acc, x) => acc + Number(x.totalMonthlyContribution || 0), 0);

        document.getElementById(`${prefix}-sum-count`).textContent = list.length;
        document.getElementById(`${prefix}-sum-emp`).textContent = formatVnd(sumEmp);
        document.getElementById(`${prefix}-sum-org`).textContent = formatVnd(sumOrg);
        document.getElementById(`${prefix}-sum-total`).textContent = formatVnd(sumTotal);
    }

    function renderInsuranceTable(type) {
        const isBhxh = type === "BHXH";
        const prefix = isBhxh ? "bhxh" : "bhyt";
        const tbody = document.getElementById(`tbody-${prefix}`);
        const sortedList = getSortedInsuranceList(type);
        const view = state.tableView[type];

        updateSortHeaderIndicators(type);
        updateInsuranceSummaryStrip(prefix, sortedList);

        const totalItems = sortedList.length;
        const totalPages = Math.max(1, Math.ceil(totalItems / view.pageSize));
        if (view.page > totalPages) view.page = totalPages;

        const startIdx = (view.page - 1) * view.pageSize;
        const pagedItems = sortedList.slice(startIdx, startIdx + view.pageSize);

        document.getElementById(`${prefix}-page-info`).textContent =
            totalItems > 0
                ? `Hiển thị ${startIdx + 1}–${startIdx + pagedItems.length} / ${totalItems} bản ghi (Trang ${view.page}/${totalPages})`
                : "Không có bản ghi nào";
        document.getElementById(`${prefix}-page-prev`).disabled = view.page <= 1;
        document.getElementById(`${prefix}-page-next`).disabled = view.page >= totalPages;

        if (pagedItems.length === 0) {
            tbody.innerHTML = `<tr><td colspan="12" class="empty-state">Không có dữ liệu quá trình ${type} phù hợp với điều kiện tra cứu.</td></tr>`;
            return;
        }

        tbody.innerHTML = pagedItems.map((item, idx) => {
            const isDeleted = Number(item.isActived) === 2;
            const salaryModeDetail = Number(item.salaryValueType) === 2
                ? `Hệ số: ${formatNumberVi(item.salaryValue)}`
                : `Lương: ${formatVnd(item.salaryAmount)}`;

            const allowanceDetail = item.allowanceValue
                ? (Number(item.allowanceValueType) === 2
                    ? ` · PC: ${formatNumberVi(item.allowanceValue)}`
                    : ` · PC: ${formatVnd(item.allowanceAmount)}`)
                : "";

            const ongoingBadge = !item.toMonth && !isDeleted
                ? `<div><span class="badge badge-ongoing">Đang tham gia</span></div>`
                : "";

            const proofCell = item.proofFilePath
                ? `<button type="button" class="btn btn-soft-primary btn-sm"
                       data-action="view-proof"
                       data-path="${escapeHtml(item.proofFilePath)}"
                       data-filename="${escapeHtml(item.evidenceFileName || "")}"
                       data-title="${escapeHtml("Chứng từ " + type + " – " + item.employeeFullName)}"
                       data-period="${escapeHtml(item.periodDisplay)}">
                       ${SVG_ICONS.eye}<span>Xem minh chứng</span>
                   </button>`
                : `<span class="emp-cell-meta">Chưa đính kèm</span>`;

            const actionsCell = isDeleted
                ? `<span class="emp-cell-meta" title="Ngày xóa: ${formatDateTimeVi(item.deletedAt)}">Đã xóa</span>`
                : `<div class="action-group">
                       <button type="button" class="btn btn-secondary btn-sm"
                           data-action="edit-insurance"
                           data-type="${type}"
                           data-id="${item.id}">
                           ${SVG_ICONS.edit}<span>Sửa</span>
                       </button>
                       <button type="button" class="btn btn-soft-danger btn-sm"
                           data-action="delete-insurance"
                           data-type="${type}"
                           data-id="${item.id}"
                           data-label="${escapeHtml("quá trình " + type + " của " + item.employeeFullName + " (" + item.periodDisplay + ")")}">
                           ${SVG_ICONS.trash}<span>Xóa</span>
                       </button>
                   </div>`;

            return `
                <tr class="${isDeleted ? "row-deleted" : ""}">
                    <td class="text-center"><strong>${startIdx + idx + 1}</strong></td>
                    <td>
                        <div class="emp-profile-cell">
                            <div class="emp-avatar" aria-hidden="true">${escapeHtml(getInitials(item.employeeFullName))}</div>
                            <div>
                                <button type="button" class="emp-link-btn"
                                    data-action="open-timeline"
                                    data-emp-id="${item.employeeId}"
                                    title="Xem Hồ sơ Timeline Bảo hiểm 360°">
                                    ${escapeHtml(item.employeeFullName)}
                                </button>
                                <div class="emp-cell-meta">${escapeHtml(item.employeeCode)} · ${escapeHtml(item.departmentName)}</div>
                            </div>
                        </div>
                    </td>
                    <td>${escapeHtml(item.unitName)}</td>
                    <td>
                        <div><strong>${escapeHtml(item.periodDisplay)}</strong></div>
                        ${ongoingBadge}
                    </td>
                    <td class="text-center"><strong>${item.totalMonths}</strong> tháng</td>
                    <td class="text-right">
                        <div class="money-main">${formatVnd(item.baseSalary)}</div>
                        <div class="money-sub">${escapeHtml(salaryModeDetail + allowanceDetail)}</div>
                    </td>
                    <td class="text-right"><span class="money-main">${formatVnd(item.employeeContribution)}</span></td>
                    <td class="text-right"><span class="money-main">${formatVnd(item.employerContribution)}</span></td>
                    <td class="text-right">
                        <div class="money-highlight">${formatVnd(item.totalMonthlyContribution)}</div>
                        <div class="money-sub">Lũy kế: ${formatVnd(item.totalContributionAllMonths)}</div>
                    </td>
                    <td class="text-center">${statusBadgeHtml(item.isActived)}</td>
                    <td class="text-center">${proofCell}</td>
                    <td class="text-center">${actionsCell}</td>
                </tr>
            `;
        }).join("");
    }

    async function loadInsuranceList(type) {
        const isBhxh = type === "BHXH";
        const prefix = isBhxh ? "bhxh" : "bhyt";
        const endpoint = isBhxh ? API.bhxh : API.bhyt;
        const tbody = document.getElementById(`tbody-${prefix}`);

        const employeeID = document.getElementById(`${prefix}-filter-employee`).value;
        const isActived = document.getElementById(`${prefix}-filter-status`).value;
        const keyword = document.getElementById(`${prefix}-filter-keyword`).value;

        tbody.innerHTML = renderSkeletonRows(12, 4);

        try {
            const list = await apiRequest(buildQueryUrl(endpoint, { employeeID, isActived, keyword })) || [];
            if (isBhxh) {
                state.bhxhList = list;
            } else {
                state.bhytList = list;
            }
            state.tableView[type].page = 1;
            renderInsuranceTable(type);
        } catch (err) {
            tbody.innerHTML = `<tr><td colspan="12" class="empty-state">Không thể tải danh sách ${type}: ${escapeHtml(err.message)}</td></tr>`;
        }
    }

    // ==================== 360° EMPLOYEE INSURANCE TIMELINE ====================
    function renderTimelineTrack(records, typeClass) {
        if (!records || records.length === 0) {
            return `<div class="empty-state" style="padding:18px; border:1px dashed var(--border-strong); border-radius:8px;">Chưa có quá trình tham gia đang hiệu lực.</div>`;
        }

        const sorted = [...records].sort((a, b) => new Date(b.fromMonth) - new Date(a.fromMonth));
        return sorted.map(r => {
            const modeDesc = Number(r.salaryValueType) === 2
                ? `Hệ số lương: ${formatNumberVi(r.salaryValue)}${r.allowanceValue ? ` (+PC ${formatNumberVi(r.allowanceValue)})` : ""}`
                : `Lương: ${formatVnd(r.salaryAmount)}${r.allowanceAmount ? ` (+PC ${formatVnd(r.allowanceAmount)})` : ""}`;

            const proofLink = r.proofFilePath
                ? `<button type="button" class="btn btn-soft-primary btn-sm"
                       data-action="view-proof"
                       data-path="${escapeHtml(r.proofFilePath)}"
                       data-filename="${escapeHtml(r.evidenceFileName || "")}"
                       data-title="${escapeHtml("Chứng từ " + r.insuranceType + " – " + r.employeeFullName)}"
                       data-period="${escapeHtml(r.periodDisplay)}">
                       ${SVG_ICONS.eye}<span>Minh chứng</span>
                   </button>`
                : `<span class="emp-cell-meta">Chưa có tệp</span>`;

            return `
                <div class="timeline-node ${typeClass}">
                    <div class="timeline-node-head">
                        <span class="timeline-period">${escapeHtml(r.periodDisplay)} (${r.totalMonths} tháng)</span>
                        ${!r.toMonth ? `<span class="badge badge-ongoing">Đang tham gia</span>` : ""}
                    </div>
                    <div class="timeline-unit">${escapeHtml(r.unitName)} · <strong>${escapeHtml(modeDesc)}</strong></div>
                    <div class="timeline-meta-row">
                        <span>Trích nộp: <strong>${formatVnd(r.totalMonthlyContribution)}/tháng</strong></span>
                        ${proofLink}
                    </div>
                </div>
            `;
        }).join("");
    }

    async function openEmployeeTimeline(employeeId) {
        if (!employeeId) return;
        try {
            const [emp, bhxhRecords, bhytRecords] = await Promise.all([
                apiRequest(`${API.employees}/${employeeId}`),
                apiRequest(buildQueryUrl(API.bhxh, { employeeID: employeeId, isActived: 1 })),
                apiRequest(buildQueryUrl(API.bhyt, { employeeID: employeeId, isActived: 1 }))
            ]);

            if (!emp) return;

            document.getElementById("tl-avatar").textContent = getInitials(emp.fullName);
            document.getElementById("tl-fullname").textContent = `${emp.fullName} (${emp.employeeCode})`;
            document.getElementById("tl-submeta").textContent =
                `${emp.positionName} · ${emp.departmentName} · Học hàm: ${emp.academicRankName} · ${emp.scientificTitleName}`;

            const bhxhMonths = (bhxhRecords || []).reduce((s, x) => s + Number(x.totalMonths || 0), 0);
            const bhytMonths = (bhytRecords || []).reduce((s, x) => s + Number(x.totalMonths || 0), 0);
            const totalAcc = [...(bhxhRecords || []), ...(bhytRecords || [])]
                .reduce((s, x) => s + Number(x.totalContributionAllMonths || 0), 0);

            document.getElementById("tl-total-bhxh-months").textContent = `${bhxhMonths} tháng`;
            document.getElementById("tl-total-bhyt-months").textContent = `${bhytMonths} tháng`;
            document.getElementById("tl-total-accumulated").textContent = formatVnd(totalAcc);

            document.getElementById("tl-bhxh-track").innerHTML = renderTimelineTrack(bhxhRecords, "node-bhxh");
            document.getElementById("tl-bhyt-track").innerHTML = renderTimelineTrack(bhytRecords, "node-bhyt");

            openModal("modal-timeline");
        } catch (err) {
            showToast("Không thể mở hồ sơ Timeline cán bộ: " + err.message, true);
        }
    }

    // ==================== INSURANCE CREATE / UPDATE MODAL ====================
    function updateSalaryFieldLabels() {
        const sType = Number(document.getElementById("ins-salary-type").value);
        const aType = Number(document.getElementById("ins-allowance-type").value);

        const lblSalary = document.getElementById("lbl-ins-salary-value");
        const inpSalary = document.getElementById("ins-salary-value");
        if (sType === 2) {
            lblSalary.innerHTML = `Hệ số lương <span class="req-star">*</span>`;
            inpSalary.placeholder = "Ví dụ: 4.74";
        } else {
            lblSalary.innerHTML = `Mức tiền lương (VNĐ) <span class="req-star">*</span>`;
            inpSalary.placeholder = "Ví dụ: 15000000";
        }

        const lblAllowance = document.getElementById("lbl-ins-allowance-value");
        const inpAllowance = document.getElementById("ins-allowance-value");
        if (aType === 2) {
            lblAllowance.textContent = "Hệ số phụ cấp";
            inpAllowance.placeholder = "Ví dụ: 0.40";
        } else {
            lblAllowance.textContent = "Mức tiền phụ cấp (VNĐ)";
            inpAllowance.placeholder = "Ví dụ: 1500000";
        }

        updateLiveContributionPreview();
    }

    function updateLiveContributionPreview() {
        const type = document.getElementById("ins-type").value;
        const isBhxh = type === "BHXH";
        const empRate = isBhxh ? 0.08 : 0.015;
        const orgRate = isBhxh ? 0.175 : 0.03;

        document.getElementById("prev-emp-label").textContent = isBhxh ? "Cá nhân đóng (8%)" : "Cá nhân đóng (1,5%)";
        document.getElementById("prev-org-label").textContent = isBhxh ? "Đơn vị đóng (17,5%)" : "Đơn vị đóng (3%)";

        const sType = Number(document.getElementById("ins-salary-type").value);
        const sVal = Number(document.getElementById("ins-salary-value").value || 0);
        const aType = Number(document.getElementById("ins-allowance-type").value);
        const aVal = Number(document.getElementById("ins-allowance-value").value || 0);

        const salaryVnd = sVal > 0 ? (sType === 2 ? Math.round(sVal * BASE_REFERENCE_SALARY_VND) : Math.round(sVal)) : 0;
        const allowVnd = aVal > 0 ? (aType === 2 ? Math.round(aVal * BASE_REFERENCE_SALARY_VND) : Math.round(aVal)) : 0;
        const baseSalary = salaryVnd + allowVnd;

        const fromVal = document.getElementById("ins-from-month").value;
        const toVal = document.getElementById("ins-to-month").value;
        let months = 0;

        if (fromVal) {
            const [fy, fm] = fromVal.split("-").map(Number);
            let ty, tm;
            if (toVal) {
                [ty, tm] = toVal.split("-").map(Number);
            } else {
                const now = new Date();
                ty = now.getFullYear();
                tm = now.getMonth() + 1;
                if (ty < fy || (ty === fy && tm < fm)) {
                    ty = fy;
                    tm = fm;
                }
            }
            const diff = (ty - fy) * 12 + (tm - fm) + 1;
            months = diff > 0 ? diff : 0;
        }

        const empMoney = Math.round(baseSalary * empRate);
        const orgMoney = Math.round(baseSalary * orgRate);

        document.getElementById("prev-months").textContent = `${months} tháng`;
        document.getElementById("prev-base").textContent = formatVnd(baseSalary);
        document.getElementById("prev-emp").textContent = formatVnd(empMoney);
        document.getElementById("prev-org").textContent = formatVnd(orgMoney);
    }

    function openCreateInsuranceModal(type) {
        clearFormError("ins");
        state.selectedProofFile = null;
        state.existingProofInfo = null;

        document.getElementById("ins-type").value = type;
        document.getElementById("ins-id").value = "";
        document.getElementById("ins-modal-title").textContent =
            type === "BHXH" ? "Thêm mới quá trình đóng BHXH" : "Thêm mới quá trình đóng BHYT";

        const empSelect = document.getElementById("ins-employee-id");
        empSelect.value = state.activeEmployees.length > 0 ? String(state.activeEmployees[0].id) : "0";

        const now = new Date();
        const curMonth = `${now.getFullYear()}-${String(now.getMonth() + 1).padStart(2, "0")}`;
        document.getElementById("ins-from-month").value = curMonth;
        document.getElementById("ins-to-month").value = "";

        const firstEmp = state.activeEmployees[0];
        document.getElementById("ins-unit-name").value = firstEmp ? firstEmp.departmentName : "";

        document.getElementById("ins-salary-type").value = "2";
        document.getElementById("ins-salary-value").value = "3.66";
        document.getElementById("ins-allowance-type").value = "2";
        document.getElementById("ins-allowance-value").value = "0.25";
        document.getElementById("ins-proof-file").value = "";
        document.getElementById("ins-proof-hint").textContent =
            "Định dạng hỗ trợ: .pdf, .png, .jpg, .jpeg, .svg (dung lượng tối đa 5MB).";

        updateSalaryFieldLabels();
        openModal("modal-insurance", "ins-employee-id");
    }

    async function openEditInsuranceModal(type, id) {
        clearFormError("ins");
        state.selectedProofFile = null;
        const endpoint = type === "BHXH" ? API.bhxh : API.bhyt;

        try {
            const record = await apiRequest(`${endpoint}/${id}`);
            if (!record) return;

            document.getElementById("ins-type").value = type;
            document.getElementById("ins-id").value = String(record.id);
            document.getElementById("ins-modal-title").textContent =
                `Cập nhật quá trình ${type} – ${record.employeeFullName}`;

            document.getElementById("ins-employee-id").value = String(record.employeeId);
            document.getElementById("ins-from-month").value = toMonthInputValue(record.fromMonth);
            document.getElementById("ins-to-month").value = toMonthInputValue(record.toMonth);
            document.getElementById("ins-unit-name").value = record.unitName || "";
            document.getElementById("ins-salary-type").value = String(record.salaryValueType || 1);
            document.getElementById("ins-salary-value").value = record.salaryValue;
            document.getElementById("ins-allowance-type").value = String(record.allowanceValueType || record.salaryValueType || 1);
            document.getElementById("ins-allowance-value").value = record.allowanceValue ?? "";
            document.getElementById("ins-proof-file").value = "";

            state.existingProofInfo = record.proofFilePath
                ? { name: record.evidenceFileName || "Tệp minh chứng hiện tại", path: record.proofFilePath }
                : null;

            document.getElementById("ins-proof-hint").textContent = state.existingProofInfo
                ? `Tệp hiện tại: ${state.existingProofInfo.name}. Bỏ trống nếu giữ nguyên tệp minh chứng cũ.`
                : "Chưa có tệp đính kèm. Chọn tệp (.pdf, .png, .jpg, .jpeg, .svg tối đa 5MB) để bổ sung.";

            updateSalaryFieldLabels();
            openModal("modal-insurance", "ins-from-month");
        } catch (err) {
            showToast("Không thể tải thông tin bản ghi: " + err.message, true);
        }
    }

    function readFileAsDataUrl(file) {
        return new Promise((resolve, reject) => {
            const reader = new FileReader();
            reader.onload = () => resolve(String(reader.result));
            reader.onerror = () => reject(new Error("Không thể đọc tệp đính kèm."));
            reader.readAsDataURL(file);
        });
    }

    async function handleInsuranceFileChange(event) {
        const file = event.target.files && event.target.files[0];
        const hintEl = document.getElementById("ins-proof-hint");

        if (!file) {
            state.selectedProofFile = null;
            hintEl.textContent = state.existingProofInfo
                ? `Giữ nguyên tệp hiện tại: ${state.existingProofInfo.name}`
                : "Định dạng hỗ trợ: .pdf, .png, .jpg, .jpeg, .svg (dung lượng tối đa 5MB).";
            return;
        }

        try {
            const base64DataUrl = await readFileAsDataUrl(file);
            state.selectedProofFile = {
                name: file.name,
                base64: base64DataUrl,
                size: file.size
            };
            const kb = (file.size / 1024).toFixed(1);
            hintEl.textContent = `Đã chọn tệp đính kèm: ${file.name} (${kb} KB).`;
        } catch (err) {
            state.selectedProofFile = null;
            showToast(err.message, true);
        }
    }

    async function submitInsuranceForm(event) {
        event.preventDefault();
        clearFormError("ins");

        const type = document.getElementById("ins-type").value;
        const idVal = document.getElementById("ins-id").value;
        const isEdit = Boolean(idVal);
        const endpoint = type === "BHXH" ? API.bhxh : API.bhyt;

        const fromMonthRaw = document.getElementById("ins-from-month").value;
        const toMonthRaw = document.getElementById("ins-to-month").value;
        const allowanceRaw = document.getElementById("ins-allowance-value").value;

        const payload = {
            employeeId: Number(document.getElementById("ins-employee-id").value || 0),
            fromMonth: fromMonthRaw ? `${fromMonthRaw}-01` : "0001-01-01",
            toMonth: toMonthRaw ? `${toMonthRaw}-01` : null,
            unitName: document.getElementById("ins-unit-name").value.trim(),
            salaryValue: Number(document.getElementById("ins-salary-value").value || 0),
            salaryValueType: Number(document.getElementById("ins-salary-type").value || 1),
            allowanceValue: allowanceRaw !== "" ? Number(allowanceRaw) : null,
            allowanceValueType: allowanceRaw !== "" ? Number(document.getElementById("ins-allowance-type").value || 1) : null,
            proofFileName: state.selectedProofFile ? state.selectedProofFile.name : null,
            proofFileBase64: state.selectedProofFile ? state.selectedProofFile.base64 : null,
            ...(isEdit ? { updatedBy: 6 } : { createdBy: 6 })
        };

        const submitBtn = document.getElementById("btn-submit-insurance");
        submitBtn.disabled = true;

        try {
            if (isEdit) {
                await apiRequest(`${endpoint}/${idVal}`, { method: "PUT", body: payload });
                showToast(`Đã cập nhật thông tin quá trình ${type} thành công.`);
            } else {
                await apiRequest(endpoint, { method: "POST", body: payload });
                showToast(`Đã thêm mới quá trình tham gia ${type} thành công.`);
            }

            closeModal("modal-insurance");
            await Promise.all([loadInsuranceList(type), loadDashboard()]);
        } catch (err) {
            renderFormError("ins", err);
        } finally {
            submitBtn.disabled = false;
        }
    }

    // ==================== POPUP XEM MINH CHỨNG ====================
    function openProofViewer(filePath, title, period, fileName) {
        if (!filePath) return;

        document.getElementById("proof-modal-title").textContent = title || "Tệp minh chứng hồ sơ bảo hiểm";
        const displayFile = fileName || filePath.split("/").pop();
        document.getElementById("proof-meta-info").innerHTML =
            `<strong>Tên tệp:</strong> ${escapeHtml(displayFile)} ${period ? ` · <strong>Giai đoạn:</strong> ${escapeHtml(period)}` : ""}`;

        const btnNewTab = document.getElementById("proof-btn-newtab");
        const btnDownload = document.getElementById("proof-btn-download");
        btnNewTab.href = filePath;
        btnDownload.href = filePath;
        btnDownload.setAttribute("download", displayFile);

        const stage = document.getElementById("proof-stage");
        const lower = filePath.toLowerCase();
        if (lower.endsWith(".pdf")) {
            stage.innerHTML = `<iframe src="${escapeHtml(filePath)}" title="Tài liệu PDF minh chứng"></iframe>`;
        } else {
            stage.innerHTML = `<img src="${escapeHtml(filePath)}" alt="${escapeHtml(displayFile)}" />`;
        }

        openModal("modal-proof-viewer");
    }

    // ==================== TAB 4A: QUẢN LÝ NHÂN SỰ ====================
    async function loadEmployeesTable() {
        const tbody = document.getElementById("tbody-employees");
        const isActived = document.getElementById("emp-filter-status").value;
        const keyword = document.getElementById("emp-filter-keyword").value;

        tbody.innerHTML = renderSkeletonRows(11, 3);

        try {
            const list = await apiRequest(buildQueryUrl(API.employees, { isActived, keyword })) || [];
            state.allEmployeesList = list;

            if (list.length === 0) {
                tbody.innerHTML = `<tr><td colspan="11" class="empty-state">Không tìm thấy hồ sơ cán bộ – giảng viên phù hợp.</td></tr>`;
                return;
            }

            tbody.innerHTML = list.map((emp, idx) => {
                const isDeleted = Number(emp.isActived) === 2;
                const actions = isDeleted
                    ? `<span class="emp-cell-meta">Đã xóa</span>`
                    : `<div class="action-group">
                           <button type="button" class="btn btn-soft-primary btn-sm"
                               data-action="open-timeline" data-emp-id="${emp.id}" title="Xem Timeline Bảo hiểm 360°">
                               ${SVG_ICONS.clock}<span>Timeline</span>
                           </button>
                           <button type="button" class="btn btn-secondary btn-sm"
                               data-action="edit-employee" data-id="${emp.id}">
                               ${SVG_ICONS.edit}<span>Sửa</span>
                           </button>
                           <button type="button" class="btn btn-soft-danger btn-sm"
                               data-action="delete-employee" data-id="${emp.id}"
                               data-label="${escapeHtml(emp.fullName + " (" + emp.employeeCode + ")")}">
                               ${SVG_ICONS.trash}<span>Xóa</span>
                           </button>
                       </div>`;

                return `
                    <tr class="${isDeleted ? "row-deleted" : ""}">
                        <td class="text-center"><strong>${idx + 1}</strong></td>
                        <td><span class="code-chip">${escapeHtml(emp.employeeCode)}</span></td>
                        <td>
                            <div class="emp-profile-cell">
                                <div class="emp-avatar" aria-hidden="true">${escapeHtml(getInitials(emp.fullName))}</div>
                                <button type="button" class="emp-link-btn"
                                    data-action="open-timeline"
                                    data-emp-id="${emp.id}">
                                    ${escapeHtml(emp.fullName)}
                                </button>
                            </div>
                        </td>
                        <td>
                            <div>${escapeHtml(emp.gender)}</div>
                            <div class="emp-cell-meta">${formatDateVi(emp.dateOfBirth)}</div>
                        </td>
                        <td>
                            <div>${escapeHtml(emp.email)}</div>
                            <div class="emp-cell-meta">${escapeHtml(emp.phoneNumber)}</div>
                        </td>
                        <td>
                            <div>${escapeHtml(emp.departmentName)}</div>
                            <div class="emp-cell-meta">${escapeHtml(emp.positionName)}</div>
                        </td>
                        <td>${escapeHtml(emp.academicRankName)}</td>
                        <td>${escapeHtml(emp.scientificTitleName)}</td>
                        <td>${escapeHtml(emp.salaryBenefitMethodName)}</td>
                        <td class="text-center">${statusBadgeHtml(emp.isActived)}</td>
                        <td class="text-center">${actions}</td>
                    </tr>
                `;
            }).join("");
        } catch (err) {
            tbody.innerHTML = `<tr><td colspan="11" class="empty-state">Không thể tải danh sách cán bộ: ${escapeHtml(err.message)}</td></tr>`;
        }
    }

    function openCreateEmployeeModal() {
        clearFormError("emp");
        document.getElementById("emp-id").value = "";
        document.getElementById("emp-modal-title").textContent = "Thêm mới hồ sơ cán bộ – giảng viên";
        document.getElementById("emp-code").value = "";
        document.getElementById("emp-fullname").value = "";
        document.getElementById("emp-gender").value = "Nam";
        document.getElementById("emp-dob").value = "1992-05-15";
        document.getElementById("emp-email").value = "";
        document.getElementById("emp-phone").value = "";
        document.getElementById("emp-department").value = "Khoa Công nghệ thông tin";
        document.getElementById("emp-position").value = "Giảng viên";

        const firstRank = state.activeCatalogOptions.academicRank[0];
        const firstTitle = state.activeCatalogOptions.scientificTitle[0];
        const firstMethod = state.activeCatalogOptions.salaryBenefitMethod[0];
        document.getElementById("emp-academic-rank").value = firstRank ? String(firstRank.id) : "0";
        document.getElementById("emp-scientific-title").value = firstTitle ? String(firstTitle.id) : "0";
        document.getElementById("emp-benefit-method").value = firstMethod ? String(firstMethod.id) : "0";

        openModal("modal-employee", "emp-code");
    }

    async function openEditEmployeeModal(id) {
        clearFormError("emp");
        try {
            const emp = await apiRequest(`${API.employees}/${id}`);
            if (!emp) return;

            document.getElementById("emp-id").value = String(emp.id);
            document.getElementById("emp-modal-title").textContent = `Cập nhật hồ sơ: ${emp.fullName} (${emp.employeeCode})`;
            document.getElementById("emp-code").value = emp.employeeCode;
            document.getElementById("emp-fullname").value = emp.fullName;
            document.getElementById("emp-gender").value = emp.gender;
            document.getElementById("emp-dob").value = toDateInputValue(emp.dateOfBirth);
            document.getElementById("emp-email").value = emp.email;
            document.getElementById("emp-phone").value = emp.phoneNumber;
            document.getElementById("emp-department").value = emp.departmentName;
            document.getElementById("emp-position").value = emp.positionName;
            document.getElementById("emp-academic-rank").value = String(emp.academicRankId);
            document.getElementById("emp-scientific-title").value = String(emp.scientificTitleId);
            document.getElementById("emp-benefit-method").value = String(emp.salaryBenefitMethodId);

            openModal("modal-employee", "emp-fullname");
        } catch (err) {
            showToast("Không thể tải hồ sơ nhân sự: " + err.message, true);
        }
    }

    async function submitEmployeeForm(event) {
        event.preventDefault();
        clearFormError("emp");

        const idVal = document.getElementById("emp-id").value;
        const isEdit = Boolean(idVal);
        const dobRaw = document.getElementById("emp-dob").value;

        const payload = {
            employeeCode: document.getElementById("emp-code").value.trim(),
            fullName: document.getElementById("emp-fullname").value.trim(),
            gender: document.getElementById("emp-gender").value,
            dateOfBirth: dobRaw || "0001-01-01",
            email: document.getElementById("emp-email").value.trim(),
            phoneNumber: document.getElementById("emp-phone").value.trim(),
            departmentName: document.getElementById("emp-department").value.trim(),
            positionName: document.getElementById("emp-position").value.trim(),
            academicRankId: Number(document.getElementById("emp-academic-rank").value || 0),
            scientificTitleId: Number(document.getElementById("emp-scientific-title").value || 0),
            salaryBenefitMethodId: Number(document.getElementById("emp-benefit-method").value || 0)
        };

        const btn = document.getElementById("btn-submit-employee");
        btn.disabled = true;

        try {
            if (isEdit) {
                await apiRequest(`${API.employees}/${idVal}`, { method: "PUT", body: payload });
                showToast("Đã cập nhật thông tin hồ sơ cán bộ thành công.");
            } else {
                await apiRequest(API.employees, { method: "POST", body: payload });
                showToast("Đã thêm mới hồ sơ cán bộ thành công.");
            }

            closeModal("modal-employee");
            await Promise.all([refreshReferenceData(), loadEmployeesTable(), loadDashboard()]);
        } catch (err) {
            renderFormError("emp", err);
        } finally {
            btn.disabled = false;
        }
    }

    // ==================== TAB 4B: QUẢN LÝ 3 DANH MỤC HRM ====================
    function switchCatalogSubTab(catalogKey) {
        if (!API.catalogs[catalogKey]) return;
        state.currentCatalogKey = catalogKey;

        document.querySelectorAll(".sub-tab-btn").forEach(btn => {
            const isSelected = btn.dataset.catalog === catalogKey;
            btn.classList.toggle("active", isSelected);
            btn.setAttribute("aria-selected", String(isSelected));
        });

        const cfg = API.catalogs[catalogKey];
        document.getElementById("catalog-section-title").textContent = cfg.tableTitle;
        document.getElementById("btn-add-catalog").textContent = `+ Thêm ${cfg.label}`;

        loadCatalogTable();
    }

    async function loadCatalogTable() {
        const cfg = API.catalogs[state.currentCatalogKey];
        const tbody = document.getElementById("tbody-catalog");
        const isActived = document.getElementById("cat-filter-status").value;
        const keyword = document.getElementById("cat-filter-keyword").value;

        try {
            const list = await apiRequest(buildQueryUrl(cfg.endpoint, { isActived, keyword })) || [];
            state.catalogItems = list;

            if (list.length === 0) {
                tbody.innerHTML = `<tr><td colspan="6" class="empty-state">Không có dữ liệu ${escapeHtml(cfg.label)} phù hợp.</td></tr>`;
                return;
            }

            tbody.innerHTML = list.map((item, idx) => {
                const isDeleted = Number(item.isActived) === 2;
                const actions = isDeleted
                    ? `<span class="emp-cell-meta">Đã xóa</span>`
                    : `<div class="action-group">
                           <button type="button" class="btn btn-secondary btn-sm"
                               data-action="edit-catalog" data-id="${item.id}">
                               ${SVG_ICONS.edit}<span>Sửa</span>
                           </button>
                           <button type="button" class="btn btn-soft-danger btn-sm"
                               data-action="delete-catalog" data-id="${item.id}"
                               data-label="${escapeHtml(cfg.label + " " + item.name)}">
                               ${SVG_ICONS.trash}<span>Xóa</span>
                           </button>
                       </div>`;

                return `
                    <tr class="${isDeleted ? "row-deleted" : ""}">
                        <td class="text-center"><strong>${idx + 1}</strong></td>
                        <td><span class="code-chip">${escapeHtml(item.code)}</span></td>
                        <td><strong>${escapeHtml(item.name)}</strong></td>
                        <td>${escapeHtml(item.description || "—")}</td>
                        <td class="text-center">${statusBadgeHtml(item.isActived)}</td>
                        <td class="text-center">${actions}</td>
                    </tr>
                `;
            }).join("");
        } catch (err) {
            tbody.innerHTML = `<tr><td colspan="6" class="empty-state">Không thể tải danh mục: ${escapeHtml(err.message)}</td></tr>`;
        }
    }

    function openCreateCatalogModal() {
        clearFormError("cat");
        const cfg = API.catalogs[state.currentCatalogKey];
        document.getElementById("cat-id").value = "";
        document.getElementById("cat-modal-title").textContent = `Thêm mới ${cfg.label}`;
        document.getElementById("cat-code").value = "";
        document.getElementById("cat-name").value = "";
        document.getElementById("cat-description").value = "";
        openModal("modal-catalog", "cat-code");
    }

    async function openEditCatalogModal(id) {
        clearFormError("cat");
        const cfg = API.catalogs[state.currentCatalogKey];
        try {
            const item = await apiRequest(`${cfg.endpoint}/${id}`);
            if (!item) return;

            document.getElementById("cat-id").value = String(item.id);
            document.getElementById("cat-modal-title").textContent = `Cập nhật ${cfg.label}: ${item.name}`;
            document.getElementById("cat-code").value = item.code;
            document.getElementById("cat-name").value = item.name;
            document.getElementById("cat-description").value = item.description || "";
            openModal("modal-catalog", "cat-name");
        } catch (err) {
            showToast("Không thể tải chi tiết danh mục: " + err.message, true);
        }
    }

    async function submitCatalogForm(event) {
        event.preventDefault();
        clearFormError("cat");

        const cfg = API.catalogs[state.currentCatalogKey];
        const idVal = document.getElementById("cat-id").value;
        const isEdit = Boolean(idVal);

        const payload = {
            code: document.getElementById("cat-code").value.trim(),
            name: document.getElementById("cat-name").value.trim(),
            description: document.getElementById("cat-description").value.trim() || null
        };

        const btn = document.getElementById("btn-submit-catalog");
        btn.disabled = true;

        try {
            if (isEdit) {
                await apiRequest(`${cfg.endpoint}/${idVal}`, { method: "PUT", body: payload });
                showToast(`Đã cập nhật danh mục ${cfg.label} thành công.`);
            } else {
                await apiRequest(cfg.endpoint, { method: "POST", body: payload });
                showToast(`Đã thêm mới danh mục ${cfg.label} thành công.`);
            }

            closeModal("modal-catalog");
            await Promise.all([refreshReferenceData(), loadCatalogTable(), loadEmployeesTable()]);
        } catch (err) {
            renderFormError("cat", err);
        } finally {
            btn.disabled = false;
        }
    }

    // ==================== DELETE CONFIRMATION ====================
    function requestDelete(label, asyncDeleteFn) {
        document.getElementById("confirm-delete-message").textContent =
            `Bạn có chắc chắn muốn xóa ${label} không?`;
        state.pendingDeleteAction = asyncDeleteFn;
        openModal("modal-confirm-delete", "btn-confirm-delete-exec");
    }

    async function executePendingDelete() {
        if (!state.pendingDeleteAction) return;
        const btn = document.getElementById("btn-confirm-delete-exec");
        btn.disabled = true;

        try {
            await state.pendingDeleteAction();
            closeModal("modal-confirm-delete");
        } catch (err) {
            showToast("Không thể xóa bản ghi: " + err.message, true);
        } finally {
            btn.disabled = false;
            state.pendingDeleteAction = null;
        }
    }

    // ==================== EVENT BINDINGS ====================
    function setStatusChipValue(groupPrefix, val) {
        document.getElementById(`${groupPrefix}-filter-status`).value = val;
        document.querySelectorAll(`.status-chip[data-chip-group="${groupPrefix}"]`).forEach(chip => {
            chip.classList.toggle("active", chip.dataset.chipVal === val);
        });
    }

    function bindEvents() {
        document.querySelectorAll(".nav-tab-btn").forEach(btn => {
            btn.addEventListener("click", () => switchTab(btn.dataset.tab));
        });

        document.querySelectorAll("[data-goto-tab]").forEach(btn => {
            btn.addEventListener("click", () => switchTab(btn.dataset.gotoTab));
        });

        const mobileMenuBtn = document.getElementById("btn-mobile-menu");
        const sidebar = document.getElementById("app-sidebar");
        mobileMenuBtn.addEventListener("click", () => {
            const isOpen = sidebar.classList.toggle("mobile-open");
            mobileMenuBtn.setAttribute("aria-expanded", String(isOpen));
        });

        document.getElementById("btn-theme-toggle").addEventListener("click", () => {
            const current = document.documentElement.getAttribute("data-theme") || "light";
            applyTheme(current === "dark" ? "light" : "dark");
        });

        document.getElementById("btn-refresh-dashboard").addEventListener("click", () => {
            loadDashboard();
            showToast("Đã cập nhật số liệu tổng quan mới nhất.");
        });

        // Excel Export & Print Buttons
        document.getElementById("btn-export-bhxh").addEventListener("click", () => exportInsuranceExcelCsv("BHXH"));
        document.getElementById("btn-export-bhyt").addEventListener("click", () => exportInsuranceExcelCsv("BHYT"));
        document.getElementById("btn-export-emp").addEventListener("click", exportEmployeesExcelCsv);
        document.getElementById("btn-print-bhxh").addEventListener("click", () => window.print());
        document.getElementById("btn-print-bhyt").addEventListener("click", () => window.print());

        // Segmented Status Filter Chips
        document.querySelectorAll(".status-chip").forEach(chip => {
            chip.addEventListener("click", () => {
                const grp = chip.dataset.chipGroup;
                setStatusChipValue(grp, chip.dataset.chipVal);
                loadInsuranceList(grp.toUpperCase());
            });
        });

        // Sortable Column Headers
        document.querySelectorAll(".th-sort-btn").forEach(btn => {
            btn.addEventListener("click", () => {
                const type = btn.dataset.sortTable;
                const field = btn.dataset.sortField;
                const view = state.tableView[type];
                if (view.sortField === field) {
                    view.sortDir = view.sortDir === "asc" ? "desc" : "asc";
                } else {
                    view.sortField = field;
                    view.sortDir = field === "employeeFullName" ? "asc" : "desc";
                }
                view.page = 1;
                renderInsuranceTable(type);
            });
        });

        // Pagination Controls (BHXH & BHYT)
        ["BHXH", "BHYT"].forEach(type => {
            const prefix = type.toLowerCase();
            document.getElementById(`${prefix}-page-size`).addEventListener("change", e => {
                state.tableView[type].pageSize = Number(e.target.value || 10);
                state.tableView[type].page = 1;
                renderInsuranceTable(type);
            });
            document.getElementById(`${prefix}-page-prev`).addEventListener("click", () => {
                if (state.tableView[type].page > 1) {
                    state.tableView[type].page -= 1;
                    renderInsuranceTable(type);
                }
            });
            document.getElementById(`${prefix}-page-next`).addEventListener("click", () => {
                state.tableView[type].page += 1;
                renderInsuranceTable(type);
            });
        });

        // Modal Close & Keyboard Shortcuts (ESC & Ctrl+K)
        document.querySelectorAll("[data-close-modal]").forEach(btn => {
            btn.addEventListener("click", () => closeModal(btn.dataset.closeModal));
        });

        document.addEventListener("keydown", e => {
            if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === "k") {
                e.preventDefault();
                if (state.currentTabId === "tab-dashboard") {
                    switchTab("tab-bhxh");
                }
                const inputMap = {
                    "tab-bhxh": "bhxh-filter-keyword",
                    "tab-bhyt": "bhyt-filter-keyword",
                    "tab-hrm": "emp-filter-keyword"
                };
                const targetInput = document.getElementById(inputMap[state.currentTabId] || "bhxh-filter-keyword");
                if (targetInput) targetInput.focus();
                return;
            }

            if (e.key === "Escape") {
                const openModals = document.querySelectorAll(".modal-backdrop.open");
                if (openModals.length > 0) {
                    closeModal(openModals[openModals.length - 1].id);
                } else {
                    closeMobileSidebar();
                }
            }
        });

        const dropzone = document.getElementById("ins-dropzone");
        ["dragenter", "dragover"].forEach(ev => {
            dropzone.addEventListener(ev, () => dropzone.classList.add("drag-over"));
        });
        ["dragleave", "drop"].forEach(ev => {
            dropzone.addEventListener(ev, () => dropzone.classList.remove("drag-over"));
        });

        // BHXH Filters
        const debouncedBhxhSearch = debounce(() => loadInsuranceList("BHXH"));
        document.getElementById("btn-add-bhxh").addEventListener("click", () => openCreateInsuranceModal("BHXH"));
        document.getElementById("bhxh-btn-search").addEventListener("click", () => loadInsuranceList("BHXH"));
        document.getElementById("bhxh-filter-employee").addEventListener("change", () => loadInsuranceList("BHXH"));
        document.getElementById("bhxh-filter-keyword").addEventListener("input", debouncedBhxhSearch);
        document.getElementById("bhxh-btn-reset").addEventListener("click", () => {
            document.getElementById("bhxh-filter-employee").value = "";
            setStatusChipValue("bhxh", "1");
            document.getElementById("bhxh-filter-keyword").value = "";
            loadInsuranceList("BHXH");
        });

        // BHYT Filters
        const debouncedBhytSearch = debounce(() => loadInsuranceList("BHYT"));
        document.getElementById("btn-add-bhyt").addEventListener("click", () => openCreateInsuranceModal("BHYT"));
        document.getElementById("bhyt-btn-search").addEventListener("click", () => loadInsuranceList("BHYT"));
        document.getElementById("bhyt-filter-employee").addEventListener("change", () => loadInsuranceList("BHYT"));
        document.getElementById("bhyt-filter-keyword").addEventListener("input", debouncedBhytSearch);
        document.getElementById("bhyt-btn-reset").addEventListener("click", () => {
            document.getElementById("bhyt-filter-employee").value = "";
            setStatusChipValue("bhyt", "1");
            document.getElementById("bhyt-filter-keyword").value = "";
            loadInsuranceList("BHYT");
        });

        // Insurance Modal Form
        document.getElementById("form-insurance").addEventListener("submit", submitInsuranceForm);
        document.getElementById("ins-proof-file").addEventListener("change", handleInsuranceFileChange);
        document.getElementById("ins-salary-type").addEventListener("change", updateSalaryFieldLabels);
        document.getElementById("ins-allowance-type").addEventListener("change", updateSalaryFieldLabels);
        ["ins-salary-value", "ins-allowance-value", "ins-from-month", "ins-to-month"].forEach(id => {
            document.getElementById(id).addEventListener("input", updateLiveContributionPreview);
        });
        document.getElementById("ins-employee-id").addEventListener("change", e => {
            if (!document.getElementById("ins-id").value) {
                const emp = state.activeEmployees.find(x => x.id === Number(e.target.value));
                if (emp) {
                    document.getElementById("ins-unit-name").value = emp.departmentName;
                }
            }
        });

        // Employees
        const debouncedEmpSearch = debounce(loadEmployeesTable);
        document.getElementById("btn-add-employee").addEventListener("click", openCreateEmployeeModal);
        document.getElementById("emp-btn-search").addEventListener("click", loadEmployeesTable);
        document.getElementById("emp-filter-status").addEventListener("change", loadEmployeesTable);
        document.getElementById("emp-filter-keyword").addEventListener("input", debouncedEmpSearch);
        document.getElementById("emp-btn-reset").addEventListener("click", () => {
            document.getElementById("emp-filter-status").value = "1";
            document.getElementById("emp-filter-keyword").value = "";
            loadEmployeesTable();
        });
        document.getElementById("form-employee").addEventListener("submit", submitEmployeeForm);

        // Catalogs
        const debouncedCatSearch = debounce(loadCatalogTable);
        document.querySelectorAll(".sub-tab-btn").forEach(btn => {
            btn.addEventListener("click", () => switchCatalogSubTab(btn.dataset.catalog));
        });
        document.getElementById("btn-add-catalog").addEventListener("click", openCreateCatalogModal);
        document.getElementById("cat-btn-search").addEventListener("click", loadCatalogTable);
        document.getElementById("cat-filter-status").addEventListener("change", loadCatalogTable);
        document.getElementById("cat-filter-keyword").addEventListener("input", debouncedCatSearch);
        document.getElementById("cat-btn-reset").addEventListener("click", () => {
            document.getElementById("cat-filter-status").value = "1";
            document.getElementById("cat-filter-keyword").value = "";
            loadCatalogTable();
        });
        document.getElementById("form-catalog").addEventListener("submit", submitCatalogForm);

        document.getElementById("btn-confirm-delete-exec").addEventListener("click", executePendingDelete);

        // Delegated Actions
        document.body.addEventListener("click", e => {
            const focusLink = e.target.closest("[data-focus-target]");
            if (focusLink) {
                e.preventDefault();
                const targetEl = document.getElementById(focusLink.dataset.focusTarget);
                if (targetEl) targetEl.focus();
                return;
            }

            const btn = e.target.closest("[data-action]");
            if (!btn) return;

            const action = btn.dataset.action;

            if (action === "open-timeline") {
                openEmployeeTimeline(Number(btn.dataset.empId));
            } else if (action === "view-proof") {
                openProofViewer(
                    btn.dataset.path,
                    btn.dataset.title,
                    btn.dataset.period,
                    btn.dataset.filename
                );
            } else if (action === "edit-insurance") {
                openEditInsuranceModal(btn.dataset.type, Number(btn.dataset.id));
            } else if (action === "delete-insurance") {
                const type = btn.dataset.type;
                const id = Number(btn.dataset.id);
                const endpoint = type === "BHXH" ? API.bhxh : API.bhyt;
                requestDelete(btn.dataset.label, async () => {
                    await apiRequest(`${endpoint}/${id}?deletedBy=6`, { method: "DELETE" });
                    showToast(`Đã xóa thông tin quá trình đóng ${type}.`);
                    await Promise.all([loadInsuranceList(type), loadDashboard()]);
                });
            } else if (action === "edit-employee") {
                openEditEmployeeModal(Number(btn.dataset.id));
            } else if (action === "delete-employee") {
                const id = Number(btn.dataset.id);
                requestDelete(`hồ sơ cán bộ ${btn.dataset.label}`, async () => {
                    await apiRequest(`${API.employees}/${id}`, { method: "DELETE" });
                    showToast("Đã xóa hồ sơ cán bộ thành công.");
                    await Promise.all([refreshReferenceData(), loadEmployeesTable(), loadDashboard()]);
                });
            } else if (action === "edit-catalog") {
                openEditCatalogModal(Number(btn.dataset.id));
            } else if (action === "delete-catalog") {
                const id = Number(btn.dataset.id);
                const cfg = API.catalogs[state.currentCatalogKey];
                requestDelete(btn.dataset.label, async () => {
                    await apiRequest(`${cfg.endpoint}/${id}`, { method: "DELETE" });
                    showToast(`Đã xóa danh mục ${cfg.label} thành công.`);
                    await Promise.all([refreshReferenceData(), loadCatalogTable(), loadEmployeesTable()]);
                });
            }
        });
    }

    // ==================== INITIALIZATION ====================
    document.addEventListener("DOMContentLoaded", async () => {
        initTheme();
        bindEvents();
        await Promise.all([refreshReferenceData(), loadDashboard()]);
    });
})();
