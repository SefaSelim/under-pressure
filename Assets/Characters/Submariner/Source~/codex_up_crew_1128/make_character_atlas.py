from pathlib import Path

import numpy as np
from PIL import Image


ROOT = Path(__file__).parent
SIDE = 256
Y, X = np.mgrid[0:SIDE, 0:SIDE]
LAYOUT = [
    ("Suit",   (151, 141, 101), 3, 112),
    ("Seam",   (118, 108, 78),  2, 101),
    ("Canvas", (102, 99, 72),   2, 74),
    ("Rubber", (50, 53, 49),    2, 128),
    ("Metal",  (158, 144, 103), 202, 159),
    ("Lens",   (44, 53, 54),    54, 232),
    ("Red",    (155, 71, 54),   2, 94),
    ("Mask",   (184, 173, 137), 4, 132),
    ("Sole",   (48, 46, 39),    2, 79),
    ("Stitch", (184, 171, 126), 7, 131),
    ("Lining", (69, 69, 53),    2, 86),
]


def periodic_noise(rng, nx, ny=None):
    if ny is None:
        ny=nx
    v=rng.uniform(-1,1,(ny,nx))
    x=X*nx/SIDE
    y=Y*ny/SIDE
    ix,iy=np.floor(x).astype(int),np.floor(y).astype(int)
    fx=x-ix
    fy=y-iy
    fx=fx*fx*(3-2*fx)
    fy=fy*fy*(3-2*fy)
    return ((v[iy,ix]*(1-fx)+v[iy,(ix+1)%nx]*fx)*(1-fy) +
            (v[(iy+1)%ny,ix]*(1-fx)+v[(iy+1)%ny,(ix+1)%nx]*fx)*fy)


def make_tile(key, rgb, metallic, smooth, seed):
    rng=np.random.default_rng(seed)
    base=np.array(rgb,dtype=float)
    soft=periodic_noise(rng,5,6)
    patch=periodic_noise(rng,13,11)
    fleck=periodic_noise(rng,39,42)
    dust=periodic_noise(rng,89,94)
    grain=np.clip(rng.normal(0,.54,(SIDE,SIDE)),-1.5,1.5)
    tint=np.zeros((SIDE,SIDE,3))
    field=soft*4+patch*3+fleck*2.2+dust*1.8+grain*1.3
    mvar=np.zeros_like(field)
    gloss=4*soft+2.5*patch+2*dust
    if key in ("Suit","Seam","Lining","Red"):
        # Sparse irregular khaki/green fibre populations through a broad pigment field.
        # Their edges soften into surrounding cotton; folds and lighting are provided by geometry.
        pigment=periodic_noise(rng,17,8)*.56+periodic_noise(rng,33,22)*.29+fleck*.15
        dark=np.clip((-pigment-.30)*1.6,0,.75)
        fade=np.clip((pigment-.23)*1.45,0,.72)
        weight={"Suit":1.0,"Seam":.70,"Lining":.48,"Red":.62}[key]
        tint+=(fade[:,:,None]*np.array([12,9,5])-dark[:,:,None]*np.array([13,12,8]))*weight
        weave=np.cos(2*np.pi*X/4+.19*patch)*np.cos(2*np.pi*Y/4+.23*soft)
        field=weight*(soft*6+patch*4.8+fleck*3.5+dust*2.0+grain*1.4+weave*1.8)
        gloss+=(pigment*9+weave*4)*weight
    elif key in ("Canvas","Stitch"):
        # Alternating 2-over-2 interlace, with slightly irregular thread thickness.
        u=2*np.pi*X/6+soft*.36
        v=2*np.pi*Y/4+patch*.32
        over=(.5+.5*np.sin(np.pi*X/6)*np.sin(np.pi*Y/4))
        interlace=over*np.cos(u)+(1-over)*np.cos(v)
        warp=periodic_noise(rng,76,12)
        if key=="Canvas":
            field=soft*4.5+patch*4.0+warp*2.7+interlace*6.2+grain*1.9
            gloss+=interlace*5+warp*2
        else:
            field=soft*3+patch*2+warp*1.5+interlace*3+grain*.8
    elif key in ("Rubber","Sole"):
        bloom=np.clip((soft*.48+patch*.52-.25)*1.3,0,.56)
        tint+=bloom[:,:,None]*np.array([9,9,7])
        field=soft*3+patch*2.5+fleck*2.1+dust*2+grain*1.6
        gloss+=fleck*4-bloom*15
    elif key=="Metal":
        oxide=np.clip((soft*.46+patch*.42+fleck*.12-.18)*1.3,0,.70)
        brush=periodic_noise(rng,8,115)
        tint-=oxide[:,:,None]*np.array([30,22,12])
        field=soft*4+patch*4+fleck*3+brush*3.1+grain*1.0
        gloss+=brush*7-oxide*46
        mvar=-oxide*34+dust*5
    elif key=="Lens":
        # Broad optical tint only. Directional light and reflections supply the highlights.
        cool=(np.cos(2*np.pi*(Y/SIDE-.18))*.53+
              np.cos(2*np.pi*(X/SIDE-.23))*.19)
        tint+=cool[:,:,None]*np.array([3.0,5.5,6.8])
        field=soft*.9+patch*.7+dust*.55+grain*.28
        gloss=soft*2+patch*.7
    elif key=="Mask":
        pale=np.clip((soft*.36+patch*.44+fleck*.20-.27)*1.6,0,.65)
        tint+=pale[:,:,None]*np.array([8,7,4])
        field=soft*4.7+patch*3.8+fleck*2.6+dust*2.3+grain*1.1
        gloss+=fleck*5
    albedo=np.uint8(np.round(np.clip(base+tint+field[:,:,None]*[1,.98,.91],0,255)))
    packed=np.zeros((SIDE,SIDE,4),dtype=np.uint8)
    packed[:,:,0]=np.uint8(np.round(np.clip(metallic+mvar,0,255)))
    packed[:,:,3]=np.uint8(np.round(np.clip(smooth+gloss,0,255)))
    return albedo,packed


def main():
    # Fallback unused tiles remain visually coherent even on texture inspections.
    base=np.full((1024,1024,3),[107,100,74],dtype=np.uint8)
    mask=np.full((1024,1024,4),[2,0,0,94],dtype=np.uint8)
    for i,(key,rgb,metallic,smooth) in enumerate(LAYOUT):
        tile,pbr=make_tile(key,rgb,metallic,smooth,11681+i)
        row=3-i//4
        col=i%4
        dest=(slice(row*SIDE,(row+1)*SIDE),slice(col*SIDE,(col+1)*SIDE))
        base[dest]=tile
        mask[dest]=pbr
    Image.fromarray(base).save(ROOT/"Character_01.png",compress_level=8)
    Image.fromarray(mask).save(ROOT/"Character_Surface.png",compress_level=8)
    disk_rgb=np.asarray(Image.open(ROOT/"Character_01.png"))
    disk_mask=np.asarray(Image.open(ROOT/"Character_Surface.png"))
    assert disk_rgb.shape==(1024,1024,3)
    assert disk_mask.shape==(1024,1024,4) and not disk_mask[:,:,1:3].any()
    for i,(key,rgb,metallic,smooth) in enumerate(LAYOUT):
        row=3-i//4;col=i%4
        roi=(slice(row*256,(row+1)*256),slice(col*256,(col+1)*256))
        median=np.median(disk_rgb[roi],axis=(0,1))
        med_pbr=np.median(disk_mask[roi],axis=(0,1))
        assert np.max(np.abs(median-np.asarray(rgb)))<6,(key,median)
        assert abs(med_pbr[0]-metallic)<5 and abs(med_pbr[3]-smooth)<6,(key,med_pbr)
        print(key, col,3-row,median,med_pbr[[0,3]])


if __name__=="__main__":
    main()
