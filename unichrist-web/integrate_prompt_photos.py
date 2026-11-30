with open('unichrist-web/build_portal.py', 'r', encoding='utf-8') as f:
    code = f.read()

# Replace the hero image with prompt_campus_aerial.jpg (wide 750x500 aerial view of the campus)
code = code.replace('/images/campus_hero_byc.jpg', '/images/prompt_campus_aerial.jpg')

# Find the 4 campus photo mosaic and update it with prompt photos as well!
mosaic_old = """                    <div style="display:grid; grid-template-columns:repeat(4, 1fr); gap:12px; margin-top:14px;">
                        <div style="position:relative; border-radius:6px; overflow:hidden; height:180px;">
                            <img src="/images/campus_block_a.jpg" alt="Block A Nexus" style="width:100%; height:100%; object-fit:cover;" />
                            <div style="position:absolute; bottom:0; left:0; right:0; background:linear-gradient(to top, rgba(0,0,0,0.8), transparent); padding:12px 10px; color:#FFF; font-size:12px; font-weight:700;">
                                Block A • Nexus & Central Atrium
                            </div>
                        </div>
                        <div style="position:relative; border-radius:6px; overflow:hidden; height:180px;">
                            <img src="/images/campus_academic_block.jpg" alt="Academic Block" style="width:100%; height:100%; object-fit:cover;" />
                            <div style="position:absolute; bottom:0; left:0; right:0; background:linear-gradient(to top, rgba(0,0,0,0.8), transparent); padding:12px 10px; color:#FFF; font-size:12px; font-weight:700;">
                                Block B • Tech & Computing Laboratories
                            </div>
                        </div>
                        <div style="position:relative; border-radius:6px; overflow:hidden; height:180px;">
                            <img src="/images/campus_auditorium.jpg" alt="Auditorium" style="width:100%; height:100%; object-fit:cover;" />
                            <div style="position:absolute; bottom:0; left:0; right:0; background:linear-gradient(to top, rgba(0,0,0,0.8), transparent); padding:12px 10px; color:#FFF; font-size:12px; font-weight:700;">
                                Main Auditorium (900 Seats)
                            </div>
                        </div>
                        <div style="position:relative; border-radius:6px; overflow:hidden; height:180px;">
                            <img src="/images/campus_library.jpg" alt="Central Library" style="width:100%; height:100%; object-fit:cover;" />
                            <div style="position:absolute; bottom:0; left:0; right:0; background:linear-gradient(to top, rgba(0,0,0,0.8), transparent); padding:12px 10px; color:#FFF; font-size:12px; font-weight:700;">
                                Central Library & Research Commons
                            </div>
                        </div>
                    </div>"""

mosaic_new = """                    <div style="display:grid; grid-template-columns:repeat(3, 1fr); gap:16px; margin-top:16px;">
                        <div style="position:relative; border-radius:8px; overflow:hidden; height:240px; box-shadow:0 4px 12px rgba(0,0,0,0.08); border:1px solid #E2E8F0;">
                            <img src="/images/prompt_campus_aerial.jpg" alt="Bangalore Yeshwanthpur Campus Aerial" style="width:100%; height:100%; object-fit:cover;" />
                            <div style="position:absolute; bottom:0; left:0; right:0; background:linear-gradient(to top, rgba(11,35,67,0.95), transparent); padding:16px 14px; color:#FFF;">
                                <div style="font-size:11px; font-weight:800; color:var(--christ-gold); text-transform:uppercase; letter-spacing:0.8px;">Campus Grounds</div>
                                <div style="font-size:14px; font-weight:700; margin-top:2px;">Bangalore Yeshwanthpur Campus (BYC)</div>
                            </div>
                        </div>
                        <div style="position:relative; border-radius:8px; overflow:hidden; height:240px; box-shadow:0 4px 12px rgba(0,0,0,0.08); border:1px solid #E2E8F0;">
                            <img src="/images/prompt_academic_excellence.jpg" alt="Academic Excellence" style="width:100%; height:100%; object-fit:cover;" />
                            <div style="position:absolute; bottom:0; left:0; right:0; background:linear-gradient(to top, rgba(11,35,67,0.95), transparent); padding:16px 14px; color:#FFF;">
                                <div style="font-size:11px; font-weight:800; color:var(--christ-gold); text-transform:uppercase; letter-spacing:0.8px;">Scholarly Formation</div>
                                <div style="font-size:14px; font-weight:700; margin-top:2px;">Academic Excellence & Discovery</div>
                            </div>
                        </div>
                        <div style="position:relative; border-radius:8px; overflow:hidden; height:240px; box-shadow:0 4px 12px rgba(0,0,0,0.08); border:1px solid #E2E8F0;">
                            <img src="/images/prompt_life_at_christ.jpg" alt="Life at CHRIST" style="width:100%; height:100%; object-fit:cover;" />
                            <div style="position:absolute; bottom:0; left:0; right:0; background:linear-gradient(to top, rgba(11,35,67,0.95), transparent); padding:16px 14px; color:#FFF;">
                                <div style="font-size:11px; font-weight:800; color:var(--christ-gold); text-transform:uppercase; letter-spacing:0.8px;">Community & Culture</div>
                                <div style="font-size:14px; font-weight:700; margin-top:2px;">Life at CHRIST University</div>
                            </div>
                        </div>
                    </div>"""

if mosaic_old in code:
    code = code.replace(mosaic_old, mosaic_new)
    print("Replaced mosaic with prompt photos!")
else:
    print("Notice: mosaic_old not matched directly")

with open('unichrist-web/build_portal.py', 'w', encoding='utf-8') as f:
    f.write(code)

print("Saved build_portal.py")
